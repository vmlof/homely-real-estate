using Homely.Domain.Common;

namespace Homely.Application.Abstractions.Photos;

public interface IPropertyPhotoStore
{
    Task<Result<Guid>> UploadFileAsync(
        Guid id,
        Stream fileStream,
        string fileName,
        string contentType,
        CancellationToken cancellationToken = default);

    Task<Result> DeleteFileAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
