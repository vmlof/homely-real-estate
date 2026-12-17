using Homely.Application.Abstractions.Photos;

namespace Homely.Api.Common.Adapters;

internal sealed class FormUploadedFile(IFormFile file) : IUploadedFile
{
    public string FileName => file.FileName;
    public long Length => file.Length;
    public Stream OpenReadStream() => file.OpenReadStream();
}
