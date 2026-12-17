using Homely.Infrastructure.Storage.Local;
using Xunit;

namespace Homely.Infrastructure.UnitTests;

public sealed class LocalPhotoStoreTests
{
    [Fact]
    public async Task UploadReadAndDeletePhoto()
    {
        var directory = Path.Combine(Path.GetTempPath(), "homely-photos-" + Guid.NewGuid());
        try
        {
            var store = new LocalPhotoStore(directory, new Uri("https://localhost:7261"));
            var id = Guid.NewGuid();
            byte[] png = [0x89, 0x50, 0x4e, 0x47, 0x0d, 0x0a, 0x1a, 0x0a, 1];
            var result = await store.UploadFileAsync(id, new MemoryStream(png), "photo.png", "image/png");
            Assert.True(result.IsSuccess);
            Assert.Equal($"https://localhost:7261/property-photos/{id:D}", store.GetPreSignedUrl(id));
            var photo = await store.ReadAsync(id, png.Length, CancellationToken.None);
            Assert.NotNull(photo);
            Assert.Equal(png, photo.Content);
            Assert.EndsWith(".png", photo.FileName);
            Assert.Null(await store.ReadAsync(id, png.Length - 1, CancellationToken.None));
            Assert.True((await store.DeleteFileAsync(id)).IsSuccess);
            Assert.Null(await store.ReadAsync(id, png.Length, CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    [Fact]
    public async Task RejectsEmptyOrUnrecognizedFiles()
    {
        var directory = Path.Combine(Path.GetTempPath(), "homely-photos-" + Guid.NewGuid());
        try
        {
            var store = new LocalPhotoStore(directory, new Uri("https://localhost:7261"));
            Assert.True((await store.UploadFileAsync(Guid.NewGuid(), new MemoryStream(), "empty", "image/png")).IsFailure);
            var id = Guid.NewGuid();
            await store.UploadFileAsync(id, new MemoryStream([1, 2, 3]), "invalid", "image/png");
            Assert.Null(await store.ReadAsync(id, 100, CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }
}
