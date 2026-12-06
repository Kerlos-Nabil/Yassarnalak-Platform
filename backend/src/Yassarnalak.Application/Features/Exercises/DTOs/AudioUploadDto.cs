namespace Yassarnalak.Application.Features.Exercises.DTOs;

/// <summary>
/// The uploaded recording as the Application layer sees it. Application must not
/// depend on ASP.NET types such as IFormFile, so the controller hands over a plain stream.
/// </summary>
public class AudioUploadDto
{
    public Stream Content { get; set; } = null!;

    public string FileName { get; set; } = string.Empty;

    public string? ContentType { get; set; }
}
