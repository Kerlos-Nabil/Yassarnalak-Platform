using Yassarnalak.Domain.Exceptions;

namespace Yassarnalak.Application.Features.Exercises;

internal static class AudioFileValidator
{
    public const long MaxBytes = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions = { ".mp3", ".wav", ".m4a" };

    public static void EnsureValid(string fileName, string? contentType, MemoryStream content)
    {
        var extension = Path.GetExtension(fileName ?? string.Empty).ToLowerInvariant();

        if (!AllowedExtensions.Contains(extension))
        {
            throw new DomainValidationException("Only mp3, wav and m4a files are allowed.");
        }

        if (string.IsNullOrWhiteSpace(contentType)
            || !contentType.StartsWith("audio/", StringComparison.OrdinalIgnoreCase))
        {
            throw new DomainValidationException("The file must be an audio file.");
        }

        if (content.Length == 0)
        {
            throw new DomainValidationException("The file is empty.");
        }

        if (content.Length > MaxBytes)
        {
            throw new DomainValidationException("The file is larger than 5 MB.");
        }

        var header = content.GetBuffer().AsSpan(0, (int)Math.Min(content.Length, 12));
        if (!HasExpectedSignature(extension, header))
        {
            throw new DomainValidationException("The file content does not match its extension.");
        }
    }

    // mp3: "ID3" tag or an MPEG frame sync (11 set bits). wav: "RIFF....WAVE". m4a: "ftyp" at offset 4.
    private static bool HasExpectedSignature(string extension, ReadOnlySpan<byte> header) => extension switch
    {
        ".mp3" => header.Length >= 3
                  && ((header[0] == 'I' && header[1] == 'D' && header[2] == '3')
                      || (header[0] == 0xFF && (header[1] & 0xE0) == 0xE0)),
        ".wav" => header.Length >= 12
                  && header[..4].SequenceEqual("RIFF"u8)
                  && header.Slice(8, 4).SequenceEqual("WAVE"u8),
        ".m4a" => header.Length >= 8
                  && header.Slice(4, 4).SequenceEqual("ftyp"u8),
        _ => false
    };
}
