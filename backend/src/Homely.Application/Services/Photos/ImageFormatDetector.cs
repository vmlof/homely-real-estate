namespace Homely.Application.Services.Photos;

public static class ImageFormatDetector
{
    private sealed record ImageSignature(byte[] MagicBytes, string ContentType);

    private static readonly ImageSignature[] SupportedSignatures =
    [
        new([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], "image/png"),
        new([0xFF, 0xD8, 0xFF], "image/jpeg")
    ];

    private static readonly int MaxHeaderLength =
        SupportedSignatures.Max(s => s.MagicBytes.Length);

    public static async Task<string?> DetectContentTypeAsync(
        Stream stream,
        CancellationToken cancellationToken = default)
    {
        var header = new byte[MaxHeaderLength];

        var bytesRead = await stream.ReadAtLeastAsync(
            header,
            minimumBytes: header.Length,
            throwOnEndOfStream: false,
            cancellationToken);

        return DetectContentType(header.AsSpan(0, bytesRead));
    }

    public static string? DetectContentType(ReadOnlySpan<byte> header)
    {
        foreach (var signature in SupportedSignatures)
        {
            if (header.StartsWith(signature.MagicBytes))
                return signature.ContentType;
        }

        return null;
    }
}