namespace Yassarnalak.Application.Features.Exercises.DTOs;

/// <summary>
/// Where the audio of a published exercise comes from.
/// Sent as "generate", "upload" or "none".
/// </summary>
public enum AudioSource
{
    Generate = 0,
    Upload = 1,
    None = 2
}
