using Microsoft.EntityFrameworkCore;
using Yassarnalak.Application.Features.Community.DTOs;
using Yassarnalak.Application.Interfaces;
using Yassarnalak.Domain.Entities;
using Yassarnalak.Domain.Enums;
using Yassarnalak.Infrastructure.Persistence.Context;

namespace Yassarnalak.Infrastructure.Repositories;

public class CommunityRepository : ICommunityRepository
{
    private readonly ApplicationDbContext _context;

    public CommunityRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<Parent?> GetParentByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Parents
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == userId, cancellationToken);

    public Task<Specialist?> GetSpecialistByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Specialists
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == userId, cancellationToken);

    public Task<Doctor?> GetDoctorByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default) =>
        _context.Doctors
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == userId, cancellationToken);

    public void AddQuestion(Question question) => _context.Questions.Add(question);

    public void AddAnswer(Answer answer) => _context.Answers.Add(answer);

    public Task<Question?> GetQuestionByIdAsync(
        string questionId,
        bool includeAnswer = false,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Question> query = _context.Questions;

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        if (includeAnswer)
        {
            query = query.Include(q => q.Answer);
        }

        return query.FirstOrDefaultAsync(q => q.Id == questionId, cancellationToken);
    }

    public async Task<(QuestionDetailsDto? Details, string? ParentId)> GetQuestionDetailsAsync(
        string questionId,
        CancellationToken cancellationToken = default)
    {
        var row = await _context.Questions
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
            .FirstOrDefaultAsync(cancellationToken);

        if (row is null)
        {
            return (null, null);
        }

        var details = new QuestionDetailsDto
        {
            Id = row.Id,
            Category = row.Category,
            Title = row.Title,
            Body = row.Body,
            Status = row.Status,
            IsPublished = row.Status == QuestionStatus.Published,
            CreatedAt = row.CreatedAt,
            PublishedAt = row.PublishedAt,
            Answer = row.Answer
        };

        return (details, row.ParentId);
    }

    public async Task<(List<MyQuestionDto> Items, int TotalCount)> GetMyQuestionsPageAsync(
        string parentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Where(q => q.ParentId == parentId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<SpecialistQuestionDto> Items, int TotalCount)> GetOpenQuestionsPageAsync(
        string? category,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Pending);

        if (category is not null)
        {
            query = query.Where(q => q.Category == category);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(q => q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(List<SpecialistQuestionDto> Items, int TotalCount)> GetMyAnsweredQuestionsPageAsync(
        string specialistId,
        string specialistName,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Where(q => q.Answer != null && q.Answer.SpecialistId == specialistId);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(q => q.Answer!.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
                    SpecialistName = specialistName,
                    CreatedAt = q.Answer.CreatedAt
                }
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public Task<Dictionary<string, int>> GetPublishedCountsByCategoryAsync(CancellationToken cancellationToken = default) =>
        _context.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Published && q.Answer != null)
            .GroupBy(q => q.Category)
            .Select(g => new { Category = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Category, x => x.Count, StringComparer.OrdinalIgnoreCase, cancellationToken);

    public async Task<(List<CommunityQuestionFeedItemDto> Items, int TotalCount)> GetPublicFeedPageAsync(
        string? community,
        string currentUserId,
        bool isParent,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Where(q => q.Status == QuestionStatus.Published && q.Answer != null);

        if (community is not null)
        {
            query = query.Where(q => q.Category == community);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(q => q.PublishedAt ?? q.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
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
                LikedByMe = isParent && q.Likes.Any(l => l.ParentId == currentUserId),
                PublishedAt = q.PublishedAt ?? q.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<(bool Liked, int LikeCount)> ToggleLikeAsync(
        string parentId,
        string questionId,
        CancellationToken cancellationToken = default)
    {
        var existingLike = await _context.QuestionLikes
            .FirstOrDefaultAsync(l => l.QuestionId == questionId && l.ParentId == parentId, cancellationToken);

        bool liked;
        if (existingLike is not null)
        {
            _context.QuestionLikes.Remove(existingLike);
            await _context.SaveChangesAsync(cancellationToken);
            liked = false;
        }
        else
        {
            _context.QuestionLikes.Add(new QuestionLike
            {
                QuestionId = questionId,
                ParentId = parentId,
                CreatedAt = DateTimeOffset.UtcNow
            });

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                liked = true;
            }
            catch (DbUpdateException)
            {
                liked = true;
            }
        }

        var likeCount = await _context.QuestionLikes.CountAsync(l => l.QuestionId == questionId, cancellationToken);
        return (liked, likeCount);
    }
}
