using Homely.Application.Abstractions.Photos;
using Homely.Domain.Common;
using Homely.Domain.Errors;
using Microsoft.Extensions.Logging;

namespace Homely.Application.Services.Photos;

public sealed class PropertyStorageService(
    IPropertyPhotoStore storageService,
    ILogger<PropertyStorageService> logger)
{
    internal async Task<Result<IReadOnlyList<PreparedPropertyPhoto>>> PrepareAsync(
        IReadOnlyCollection<IUploadedFile> files,
        CancellationToken cancellationToken)
    {
        var prepared = new List<PreparedPropertyPhoto>(files.Count);

        foreach (var file in files)
        {
            await using var stream = file.OpenReadStream();
            var contentType = await ImageFormatDetector.DetectContentTypeAsync(stream, cancellationToken);

            if (contentType is null)
                return Result<IReadOnlyList<PreparedPropertyPhoto>>.Failure(
                    PropertyErrors.InvalidInput("Photos must be JPEG or PNG."));

            prepared.Add(new PreparedPropertyPhoto(Guid.NewGuid(), file, contentType));
        }

        return Result<IReadOnlyList<PreparedPropertyPhoto>>.Success(prepared);
    }

    internal async Task<Result> UploadAsync(IReadOnlyList<PreparedPropertyPhoto> prepared,
        CancellationToken cancellationToken)
    {
        var attemptedIds = new List<Guid>(prepared.Count);

        try
        {
            foreach (var item in prepared)
            {
                await using var stream = item.File.OpenReadStream();
                attemptedIds.Add(item.Id);
                var upload = await storageService
                    .UploadFileAsync(item.Id, stream, Path.GetFileName(item.File.FileName),
                        item.ContentType, cancellationToken);

                if (upload.IsFailure)
                {
                    await RollbackAsync(attemptedIds);
                    return Result.Failure(upload.Error);
                }
            }
        }
        catch
        {
            await RollbackAsync(attemptedIds);
            throw;
        }

        return Result.Success();
    }

    private async Task RollbackAsync(IEnumerable<Guid> ids)
    {
        foreach (var id in ids)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            try
            {
                var result = await storageService.DeleteFileAsync(id, timeout.Token);
                if (result.IsFailure)
                    logger.LogWarning(
                        "Could not delete property photo {Id}: {Error}.", id, result.Error.Code);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Could not delete property photo {Id}.", id);
            }
        }
    }
}

public sealed record PreparedPropertyPhoto(Guid Id, IUploadedFile File, string ContentType);
