namespace Homely.Application.Abstractions.Photos;

public interface IUploadedFile
{
    string FileName { get; }
    long Length { get; }

    Stream OpenReadStream();
}
