using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions.Photos;
using Homely.Application.Services.Photos;
using Homely.Domain.Common;
using Homely.Domain.Enums;

namespace Homely.Infrastructure.Storage.Local;

public sealed class LocalPhotoStore(string directory, Uri publicBaseUrl)
    : IPropertyPhotoStore, IPropertyPhotoUrlProvider, IPropertyAlertPhotoReader
{
    private readonly string _directory = Path.GetFullPath(directory);
    private string PhotoPath(Guid id) => Path.Combine(_directory, id.ToString("D"));

    public async Task<Result<Guid>> UploadFileAsync(Guid id, Stream fileStream, string fileName,
        string contentType, CancellationToken cancellationToken = default)
    {
        if (!fileStream.CanRead || (fileStream.CanSeek && fileStream.Length == 0))
            return Result<Guid>.Failure(new Error("FileUpload.EmptyFile",
                "The uploaded file cannot be empty.",
                ErrorType.Validation));

        Directory.CreateDirectory(_directory);

        await using var output = new FileStream(PhotoPath(id), FileMode.CreateNew, FileAccess.Write,
            FileShare.None, 81920, useAsync: true);

        await fileStream.CopyToAsync(output, cancellationToken);
        return Result<Guid>.Success(id);
    }

    public Task<Result> DeleteFileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        File.Delete(PhotoPath(id));
        return Task.FromResult(Result.Success());
    }

    public string GetPreSignedUrl(Guid id) =>
        $"{publicBaseUrl.AbsoluteUri.TrimEnd('/')}/property-photos/{id:D}";

    public async Task<EmailInlineImage?> ReadAsync(Guid photoId, int maxBytes,
        CancellationToken cancellationToken)
    {
        try
        {
            await using var stream = new FileStream(PhotoPath(photoId), FileMode.Open, FileAccess.Read,
                FileShare.Read, 81920, useAsync: true);

            if (stream.Length <= 0 || stream.Length > Math.Min(maxBytes, PropertyPhotoPolicy.MaxBytesPerPhoto))
                return null;

            var bytes = new byte[(int)stream.Length];
            await stream.ReadExactlyAsync(bytes, cancellationToken);

            var extension = ImageFormatDetector.DetectContentType(bytes) switch
            {
                "image/jpeg" => "jpg",
                "image/png" => "png",
                _ => null
            };

            return extension is null
                ? null
                : new EmailInlineImage($"{photoId:N}@homely.example", $"{photoId:N}.{extension}", bytes);
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
    }
}