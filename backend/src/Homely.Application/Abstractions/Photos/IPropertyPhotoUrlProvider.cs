namespace Homely.Application.Abstractions.Photos;

public interface IPropertyPhotoUrlProvider
{
    string GetPreSignedUrl(Guid id);
}
