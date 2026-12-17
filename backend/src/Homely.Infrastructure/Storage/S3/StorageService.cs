using Amazon.S3;
using Amazon.S3.Model;
using Homely.Application.Abstractions.Email;
using Homely.Application.Abstractions.Photos;
using Homely.Application.Services.Photos;
using Homely.Domain.Common;
using Homely.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Homely.Infrastructure.Storage.S3;

public sealed class StorageService : IPropertyPhotoStore, IPropertyPhotoUrlProvider, IPropertyAlertPhotoReader
{
    private readonly IAmazonS3 _amazonS3Client;
    private readonly S3Options _s3Options;
    private readonly ILogger<StorageService> _logger;

    public StorageService(IAmazonS3 amazonS3Client, IOptions<S3Options> options, ILogger<StorageService> logger)
    {
        _amazonS3Client = amazonS3Client;
        _s3Options = options.Value;
        _logger = logger;
    }

    public async Task<Result<Guid>> UploadFileAsync(
        Guid id,
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken)
    {
        if (fileStream is null || !fileStream.CanRead || (fileStream.CanSeek && fileStream.Length == 0))
        {
            return Result<Guid>.Failure(
                new Error("FileUpload.EmptyFile", "The uploaded file cannot be empty.",
                    ErrorType.Validation));
        }

        var request = new PutObjectRequest
        {
            BucketName = _s3Options.Bucket,
            Key = ObjectKey(id),
            InputStream = fileStream,
            AutoCloseStream = false,
            ContentType = contentType,
            Metadata =
            {
                ["file-name"] = fileName
            }
        };

        await _amazonS3Client.PutObjectAsync(request, cancellationToken);
        return Result<Guid>.Success(id);
    }

    public async Task<Result> DeleteFileAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = _s3Options.Bucket,
            Key = ObjectKey(id)
        };
        await _amazonS3Client.DeleteObjectAsync(request, cancellationToken);
        return Result.Success();
    }

    public string GetPreSignedUrl(Guid id)
    {
        return _amazonS3Client.GetPreSignedURL(new GetPreSignedUrlRequest
        {
            BucketName = _s3Options.Bucket,
            Key = ObjectKey(id),
            Verb = HttpVerb.GET,
            Expires = DateTime.UtcNow.AddMinutes(15)
        });
    }

    public async Task<EmailInlineImage?> ReadAsync(Guid photoId, int maxBytes, CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(4));
        try
        {
            using var response = await _amazonS3Client.GetObjectAsync(
                _s3Options.Bucket, ObjectKey(photoId), timeout.Token);
            if (response.ContentLength <= 0 ||
                response.ContentLength > Math.Min(maxBytes, PropertyPhotoPolicy.MaxBytesPerPhoto))
                return null;

            var extension = response.Headers.ContentType switch
            {
                "image/jpeg" => "jpg",
                "image/png" => "png",
                _ => null
            };
            if (extension is null)
                return null;

            var bytes = new byte[(int)response.ContentLength];
            await response.ResponseStream.ReadExactlyAsync(bytes, timeout.Token);
            return new EmailInlineImage($"{photoId:N}@homely.example", $"{photoId:N}.{extension}", bytes);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested && timeout.IsCancellationRequested)
        {
            _logger.LogWarning("Timed out attaching property photo {PhotoId} to an alert.", photoId);
            return null;
        }
        catch (Exception exception) when (exception is Amazon.Runtime.AmazonClientException or
            Amazon.Runtime.AmazonServiceException or IOException)
        {
            _logger.LogWarning(exception, "Could not attach property photo {PhotoId} to an alert.", photoId);
            return null;
        }
    }

    private static string ObjectKey(Guid id) => $"properties/{id:D}";
}
