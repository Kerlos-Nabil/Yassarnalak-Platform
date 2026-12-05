using Yassarnalak.Application.Features.Community.DTOs;
using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Community.Validators;

public static class CommunityInputValidator
{
    public static (string Category, string Title, string Body) ValidateSubmitQuestion(SubmitQuestionRequestDto? dto)
    {
        if (dto is null)
        {
            throw new ValidationException("Request body is required.");
        }

        var errors = new Dictionary<string, string[]>();

        if (!CommunityCategories.TryNormalize(dto.Category, out var category))
        {
            var allowed = string.Join(", ", CommunityCategories.All.Select(c => c.Key));
            errors["category"] = [$"Category must be one of: {allowed}."];
        }

        var title = (dto.Title ?? string.Empty).Trim();
        if (title.Length is < 5 or > 200)
        {
            errors["title"] = ["Title must be between 5 and 200 characters."];
        }

        var body = (dto.Body ?? string.Empty).Trim();
        if (body.Length is < 10 or > 2000)
        {
            errors["body"] = ["Body must be between 10 and 2000 characters."];
        }

        if (errors.Count > 0)
        {
            throw new ValidationException("Question validation failed.", errors);
        }

        return (category, title, body);
    }

    public static string ValidateSubmitAnswer(SubmitAnswerRequestDto? dto)
    {
        if (dto is null)
        {
            throw new ValidationException("Request body is required.");
        }

        var body = (dto.Body ?? string.Empty).Trim();
        if (body.Length is < 5 or > 3000)
        {
            throw new ValidationException(
                "Answer validation failed.",
                new Dictionary<string, string[]>
                {
                    ["body"] = ["Answer must be between 5 and 3000 characters."]
                });
        }

        return body;
    }

    public static string? ValidateOptionalCategory(string? category, string fieldName = "category")
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return null;
        }

        if (!CommunityCategories.TryNormalize(category, out var normalized))
        {
            var allowed = string.Join(", ", CommunityCategories.All.Select(c => c.Key));
            throw new ValidationException(
                $"Invalid {fieldName}.",
                new Dictionary<string, string[]>
                {
                    [fieldName] = [$"Allowed values: {allowed}."]
                });
        }

        return normalized;
    }

    public static (int Page, int PageSize) NormalizePagination(int page, int pageSize)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedPageSize = pageSize < 1 ? 12 : Math.Min(pageSize, 50);
        return (normalizedPage, normalizedPageSize);
    }
}
