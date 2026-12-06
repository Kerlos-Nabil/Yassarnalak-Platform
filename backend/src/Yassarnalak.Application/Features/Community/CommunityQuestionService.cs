using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Community.DTOs;
using Yassarnalak.Application.Features.Community.Validators;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Community;

public class CommunityQuestionService : ICommunityQuestionService
{
    private readonly IApplicationDbContext _db;

    public CommunityQuestionService(IApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<MyQuestionDto> SubmitQuestionAsync(
        string userId,
        SubmitQuestionRequestDto dto,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(userId, ct);
        var (category, title, body) = CommunityInputValidator.ValidateSubmitQuestion(dto);

        var question = new Question
        {
            ParentId = parent.Id,
            Category = category,
            Title = title,
            Body = body,
            Status = QuestionStatus.Pending,
            CreatedAt = DateTimeOffset.UtcNow
        };

        _db.Questions.Add(question);
        await _db.SaveChangesAsync(ct);

        return new MyQuestionDto
        {
            Id = question.Id,
            Category = question.Category,
            Title = question.Title,
            Body = question.Body,
            Status = question.Status,
            IsPublished = false,
            CreatedAt = question.CreatedAt,
            PublishedAt = null,
            Answer = null
        };
    }

    public async Task<PagedResult<MyQuestionDto>> GetMyQuestionsAsync(
        string userId,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(userId, ct);
        var (normalizedPage, normalizedPageSize) = CommunityInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Questions
            .AsNoTracking()
            .Where(q => q.ParentId == parent.Id);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(q => new MyQuestionDto
            {
                Id = q.Id,
                Category = q.Category,
                Title = q.Title,
                Body = q.Body,
                Status = q.Status,
                IsPublished = q.Status == QuestionStatus.Published,
                CreatedAt = q.CreatedAt,
                PublishedAt = q.PublishedAt,
                Answer = q.Answer == null
                    ? null
                    : new QuestionAnswerDto
                    {
                        Id = q.Answer.Id,
                        Body = q.Answer.Body,
                        SpecialistName = q.Answer.Specialist.FullName,
                        CreatedAt = q.Answer.CreatedAt
                    }
            })
            .ToListAsync(ct);

        return PagedResult<MyQuestionDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<PagedResult<SpecialistQuestionDto>> GetOpenQuestionsAsync(
        string userId,
        string? category = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        await RequireVerifiedSpecialistAsync(userId, ct);
        var normalizedCategory = CommunityInputValidator.ValidateOptionalCategory(category);
        var (normalizedPage, normalizedPageSize) = CommunityInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Pending);

        if (normalizedCategory is not null)
        {
            query = query.Where(q => q.Category == normalizedCategory);
        }

        var totalCount = await query.CountAsync(ct);

        // Intentionally never project ParentId or Parent details
        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(q => new SpecialistQuestionDto
            {
                Id = q.Id,
                Category = q.Category,
                Title = q.Title,
                Body = q.Body,
                Status = q.Status,
                IsPublished = false,
                CreatedAt = q.CreatedAt,
                PublishedAt = null,
                Answer = null
            })
            .ToListAsync(ct);

        return PagedResult<SpecialistQuestionDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<QuestionDetailsDto> GetQuestionDetailsAsync(
        string userId,
        string? role,
        string questionId,
        CancellationToken ct = default)
    {
        var isParent = string.Equals(role, "Parent", StringComparison.OrdinalIgnoreCase);
        var isSpecialist = string.Equals(role, "Specialist", StringComparison.OrdinalIgnoreCase);

        if (isParent)
        {
            await RequireActiveParentAsync(userId, ct);
        }
        else if (isSpecialist)
        {
            await RequireVerifiedSpecialistAsync(userId, ct);
        }
        else
        {
            throw new ForbiddenException("Children and unauthorized roles cannot access questions.");
        }

        var question = await _db.Questions
            .AsNoTracking()
            .Where(q => q.Id == questionId)
            .Select(q => new
            {
                q.Id,
                q.ParentId,
                q.Category,
                q.Title,
                q.Body,
                q.Status,
                q.CreatedAt,
                q.PublishedAt,
                Answer = q.Answer == null
                    ? null
                    : new QuestionAnswerDto
                    {
                        Id = q.Answer.Id,
                        Body = q.Answer.Body,
                        SpecialistName = q.Answer.Specialist.FullName,
                        CreatedAt = q.Answer.CreatedAt
                    }
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Question not found.");

        if (isParent && question.ParentId != userId)
        {
            throw new ForbiddenException("You can only access your own questions.");
        }

        return new QuestionDetailsDto
        {
            Id = question.Id,
            Category = question.Category,
            Title = question.Title,
            Body = question.Body,
            Status = question.Status,
            IsPublished = question.Status == QuestionStatus.Published,
            CreatedAt = question.CreatedAt,
            PublishedAt = question.PublishedAt,
            Answer = question.Answer
        };
    }

    public async Task<SpecialistQuestionDto> SubmitAnswerAsync(
        string userId,
        string questionId,
        SubmitAnswerRequestDto dto,
        CancellationToken ct = default)
    {
        var specialist = await RequireVerifiedSpecialistAsync(userId, ct);
        var body = CommunityInputValidator.ValidateSubmitAnswer(dto);

        var question = await _db.Questions
            .Include(q => q.Answer)
            .FirstOrDefaultAsync(q => q.Id == questionId, ct)
            ?? throw new NotFoundException("Question not found.");

        if (question.Status != QuestionStatus.Pending || question.Answer is not null)
        {
            throw new ConflictException("This question has already been answered.");
        }

        var now = DateTimeOffset.UtcNow;
        var answer = new Answer
        {
            QuestionId = question.Id,
            SpecialistId = specialist.Id,
            Body = body,
            CreatedAt = now
        };

        question.Status = QuestionStatus.Answered;
        question.UpdatedAt = now;

        _db.Answers.Add(answer);
        await _db.SaveChangesAsync(ct);

        return new SpecialistQuestionDto
        {
            Id = question.Id,
            Category = question.Category,
            Title = question.Title,
            Body = question.Body,
            Status = question.Status,
            IsPublished = false,
            CreatedAt = question.CreatedAt,
            PublishedAt = null,
            Answer = new QuestionAnswerDto
            {
                Id = answer.Id,
                Body = answer.Body,
                SpecialistName = specialist.FullName,
                CreatedAt = answer.CreatedAt
            }
        };
    }

    public async Task<PagedResult<SpecialistQuestionDto>> GetMyAnsweredQuestionsAsync(
        string userId,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var specialist = await RequireVerifiedSpecialistAsync(userId, ct);
        var (normalizedPage, normalizedPageSize) = CommunityInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Questions
            .AsNoTracking()
            .Where(q => q.Answer != null && q.Answer.SpecialistId == specialist.Id);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(q => q.Answer!.CreatedAt)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(q => new SpecialistQuestionDto
            {
                Id = q.Id,
                Category = q.Category,
                Title = q.Title,
                Body = q.Body,
                Status = q.Status,
                IsPublished = q.Status == QuestionStatus.Published,
                CreatedAt = q.CreatedAt,
                PublishedAt = q.PublishedAt,
                Answer = new QuestionAnswerDto
                {
                    Id = q.Answer!.Id,
                    Body = q.Answer.Body,
                    SpecialistName = specialist.FullName,
                    CreatedAt = q.Answer.CreatedAt
                }
            })
            .ToListAsync(ct);

        return PagedResult<SpecialistQuestionDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<SpecialistQuestionDto> PublishQuestionAsync(
        string userId,
        string questionId,
        CancellationToken ct = default)
    {
        var specialist = await RequireVerifiedSpecialistAsync(userId, ct);

        var question = await _db.Questions
            .Include(q => q.Answer)
            .FirstOrDefaultAsync(q => q.Id == questionId, ct)
            ?? throw new NotFoundException("Question not found.");

        if (question.Status == QuestionStatus.Pending || question.Answer is null)
        {
            throw new ValidationException("Question must be answered before it can be published.");
        }

        if (question.Answer.SpecialistId != specialist.Id)
        {
            throw new ForbiddenException("Only the specialist who answered this question can publish it.");
        }

        if (question.Status == QuestionStatus.Published)
        {
            throw new ConflictException("This question is already published.");
        }

        var now = DateTimeOffset.UtcNow;
        question.Status = QuestionStatus.Published;
        question.PublishedAt = now;
        question.UpdatedAt = now;

        await _db.SaveChangesAsync(ct);

        return new SpecialistQuestionDto
        {
            Id = question.Id,
            Category = question.Category,
            Title = question.Title,
            Body = question.Body,
            Status = question.Status,
            IsPublished = true,
            CreatedAt = question.CreatedAt,
            PublishedAt = question.PublishedAt,
            Answer = new QuestionAnswerDto
            {
                Id = question.Answer.Id,
                Body = question.Answer.Body,
                SpecialistName = specialist.FullName,
                CreatedAt = question.Answer.CreatedAt
            }
        };
    }

    public async Task<List<CommunitySummaryDto>> GetCommunitiesAsync(
        string userId,
        string? role,
        CancellationToken ct = default)
    {
        await RequireCommunityAccessAsync(userId, role, allowVerifiedDoctor: true, ct);

        var counts = await _db.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Published && q.Answer != null)
            .GroupBy(q => q.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Category, x => x.Count, StringComparer.OrdinalIgnoreCase, ct);

        return CommunityCategories.All
            .Select(c => new CommunitySummaryDto
            {
                Key = c.Key,
                Label = c.Label,
                Blurb = c.Blurb,
                PublishedCount = counts.TryGetValue(c.Key, out var count) ? count : 0
            })
            .ToList();
    }

    public async Task<PagedResult<CommunityQuestionFeedItemDto>> GetPublicFeedAsync(
        string userId,
        string? role,
        string? community = null,
        int page = 1,
        int pageSize = 12,
        CancellationToken ct = default)
    {
        var isParent = await RequireCommunityAccessAsync(userId, role, allowVerifiedDoctor: false, ct);
        var normalizedCommunity = CommunityInputValidator.ValidateOptionalCategory(community, "community");
        var (normalizedPage, normalizedPageSize) = CommunityInputValidator.NormalizePagination(page, pageSize);

        var query = _db.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Published && q.Answer != null);

        if (normalizedCommunity is not null)
        {
            query = query.Where(q => q.Category == normalizedCommunity);
        }

        var totalCount = await query.CountAsync(ct);

        // Public projection: strictly excludes ParentId and any Parent/Child personal information
        var items = await query
            .OrderByDescending(q => q.PublishedAt ?? q.CreatedAt)
            .Skip((normalizedPage - 1) * normalizedPageSize)
            .Take(normalizedPageSize)
            .Select(q => new CommunityQuestionFeedItemDto
            {
                Id = q.Id,
                Category = q.Category,
                Title = q.Title,
                Body = q.Body,
                Answer = new PublicAnswerDto
                {
                    Id = q.Answer!.Id,
                    Body = q.Answer.Body,
                    SpecialistName = q.Answer.Specialist.FullName
                },
                LikeCount = q.Likes.Count,
                LikedByMe = isParent && q.Likes.Any(l => l.ParentId == userId),
                PublishedAt = q.PublishedAt ?? q.CreatedAt
            })
            .ToListAsync(ct);

        return PagedResult<CommunityQuestionFeedItemDto>.Create(items, normalizedPage, normalizedPageSize, totalCount);
    }

    public async Task<ToggleLikeResponseDto> ToggleLikeAsync(
        string userId,
        string questionId,
        CancellationToken ct = default)
    {
        var parent = await RequireActiveParentAsync(userId, ct);

        var question = await _db.Questions
            .AsNoTracking()
            .FirstOrDefaultAsync(q => q.Id == questionId, ct)
            ?? throw new NotFoundException("Question not found.");

        if (question.Status != QuestionStatus.Published)
        {
            throw new ValidationException("Only published questions can be liked.");
        }

        var existingLike = await _db.QuestionLikes
            .FirstOrDefaultAsync(l => l.QuestionId == questionId && l.ParentId == parent.Id, ct);

        bool liked;
        if (existingLike is not null)
        {
            _db.QuestionLikes.Remove(existingLike);
            await _db.SaveChangesAsync(ct);
            liked = false;
        }
        else
        {
            _db.QuestionLikes.Add(new QuestionLike
            {
                QuestionId = questionId,
                ParentId = parent.Id,
                CreatedAt = DateTimeOffset.UtcNow
            });

            try
            {
                await _db.SaveChangesAsync(ct);
                liked = true;
            }
            catch (DbUpdateException)
            {
                // Unique index prevented duplicate concurrent insert; treat as already liked
                liked = true;
            }
        }

        var likeCount = await _db.QuestionLikes.CountAsync(l => l.QuestionId == questionId, ct);

        return new ToggleLikeResponseDto
        {
            Liked = liked,
            LikeCount = likeCount
        };
    }

    // ----- Authorization Guards (always checked against live DB state) -----

    private async Task<Parent> RequireActiveParentAsync(string userId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var parent = await _db.Parents
            .FirstOrDefaultAsync(p => p.Id == userId, ct)
            ?? throw new ForbiddenException("Only parents can perform this action.");

        if (!parent.IsActive)
        {
            throw new ForbiddenException("This parent account is inactive.");
        }

        return parent;
    }

    private async Task<Specialist> RequireVerifiedSpecialistAsync(string userId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User is not authenticated.");
        }

        var specialist = await _db.Specialists
            .FirstOrDefaultAsync(s => s.Id == userId, ct)
            ?? throw new ForbiddenException("Only verified specialists can perform this action.");

        if (!specialist.IsActive)
        {
            throw new ForbiddenException("This specialist account is inactive.");
        }

        if (specialist.VerificationStatus != VerificationStatus.Approved)
        {
            throw new ForbiddenException("Only verified specialists can access this feature.");
        }

        return specialist;
    }

    private async Task<bool> RequireCommunityAccessAsync(
        string userId,
        string? role,
        bool allowVerifiedDoctor,
        CancellationToken ct)
    {
        if (string.Equals(role, "Parent", StringComparison.OrdinalIgnoreCase))
        {
            await RequireActiveParentAsync(userId, ct);
            return true;
        }

        if (string.Equals(role, "Specialist", StringComparison.OrdinalIgnoreCase))
        {
            await RequireVerifiedSpecialistAsync(userId, ct);
            return false;
        }

        if (allowVerifiedDoctor && string.Equals(role, "Doctor", StringComparison.OrdinalIgnoreCase))
        {
            var doctor = await _db.Doctors
                .FirstOrDefaultAsync(d => d.Id == userId, ct)
                ?? throw new ForbiddenException("Access denied.");

            if (!doctor.IsActive || doctor.VerificationStatus != VerificationStatus.Approved)
            {
                throw new ForbiddenException("Only verified professionals can access the community.");
            }

            return false;
        }

        throw new ForbiddenException("Children and unauthorized users cannot access the community.");
    }
}
