using System.Text.Json.Serialization;

namespace Yassarnalak.Application.Common.Models;

public class ApiResponse<T>
{
    public bool Success { get; init; }

    public T? Data { get; init; }

    public string? Message { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IDictionary<string, string[]>? Errors { get; init; }

    public static ApiResponse<T> Ok(T data, string? message = null) =>
        new() { Success = true, Data = data, Message = message };

    public static ApiResponse<T> Fail(string message, IDictionary<string, string[]>? errors = null) =>
        new() { Success = false, Data = default, Message = message, Errors = errors };

    public static ApiResponse<T> SuccessResponse(T data, string message = "Operation completed successfully.") =>
        Ok(data, message);

    public static ApiResponse<T> FailureResponse(string message, IDictionary<string, string[]>? errors = null) =>
        Fail(message, errors);
}