using Yassarnalak.Application.Features.Community.DTOs;
using Yassarnalak.Domain.Entities;

namespace Yassarnalak.Application.Interfaces;

public interface ICommunityRepository
{
    Task<Parent?> GetParentByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default);

    Task<Specialist?> GetSpecialistByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default);

    Task<Doctor?> GetDoctorByIdReadOnlyAsync(string userId, CancellationToken cancellationToken = default);

    void AddQuestion(Question question);

    void AddAnswer(Answer answer);

    Task<Question?> GetQuestionByIdAsync(
        string questionId,
        bool includeAnswer = false,
        bool asNoTracking = false,
        CancellationToken cancellationToken = default);

    Task<(QuestionDetailsDto? Details, string? ParentId)> GetQuestionDetailsAsync(
        string questionId,
        CancellationToken cancellationToken = default);

    Task<(List<MyQuestionDto> Items, int TotalCount)> GetMyQuestionsPageAsync(
        string parentId,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(List<SpecialistQuestionDto> Items, int TotalCount)> GetOpenQuestionsPageAsync(
        string? category,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(List<SpecialistQuestionDto> Items, int TotalCount)> GetMyAnsweredQuestionsPageAsync(
        string specialistId,
        string specialistName,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<Dictionary<string, int>> GetPublishedCountsByCategoryAsync(CancellationToken cancellationToken = default);

    Task<(List<CommunityQuestionFeedItemDto> Items, int TotalCount)> GetPublicFeedPageAsync(
        string? community,
        string currentUserId,
        bool isParent,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task<(bool Liked, int LikeCount)> ToggleLikeAsync(
        string parentId,
        string questionId,
        CancellationToken cancellationToken = default);
}
