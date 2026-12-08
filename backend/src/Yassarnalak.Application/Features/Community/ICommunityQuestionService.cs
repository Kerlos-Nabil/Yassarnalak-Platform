using Yassarnalak.Application.Common.Models;
using Yassarnalak.Application.Features.Community.DTOs;

namespace Yassarnalak.Application.Features.Community;

public interface ICommunityQuestionService
{
    Task<MyQuestionDto> SubmitQuestionAsync(string userId, SubmitQuestionRequestDto dto, CancellationToken ct = default);

    Task<PagedResult<MyQuestionDto>> GetMyQuestionsAsync(string userId, int page = 1, int pageSize = 12, CancellationToken ct = default);

    Task<PagedResult<SpecialistQuestionDto>> GetOpenQuestionsAsync(string userId, string? category = null, int page = 1, int pageSize = 12, CancellationToken ct = default);

    Task<QuestionDetailsDto> GetQuestionDetailsAsync(string userId, string? role, string questionId, CancellationToken ct = default);

    Task<SpecialistQuestionDto> SubmitAnswerAsync(string userId, string questionId, SubmitAnswerRequestDto dto, CancellationToken ct = default);

    Task<PagedResult<SpecialistQuestionDto>> GetMyAnsweredQuestionsAsync(string userId, int page = 1, int pageSize = 12, CancellationToken ct = default);

    Task<SpecialistQuestionDto> PublishQuestionAsync(string userId, string questionId, CancellationToken ct = default);

    Task<List<CommunitySummaryDto>> GetCommunitiesAsync(string userId, string? role, CancellationToken ct = default);

    Task<PagedResult<CommunityQuestionFeedItemDto>> GetPublicFeedAsync(string userId, string? role, string? community = null, int page = 1, int pageSize = 12, CancellationToken ct = default);

    Task<ToggleLikeResponseDto> ToggleLikeAsync(string userId, string questionId, CancellationToken ct = default);
}
