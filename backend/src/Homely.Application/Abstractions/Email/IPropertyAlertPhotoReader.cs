namespace Homely.Application.Abstractions.Email;

public interface IPropertyAlertPhotoReader
{
    Task<EmailInlineImage?> ReadAsync(Guid photoId, int maxBytes, CancellationToken cancellationToken);
}
