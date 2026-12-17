using Homely.Application.Services.Photos;
using Homely.Infrastructure.Storage.Local;

namespace Homely.Api.Configurations;

public static class LocalPropertyPhotoConfiguration
{
    public static void MapLocalPropertyPhotos(this WebApplication app)
    {
        if (!string.Equals(app.Configuration["PhotoStorage:Provider"], "Local", StringComparison.OrdinalIgnoreCase))
            return;

        app.MapGet("/property-photos/{id:guid}",
            async (Guid id, LocalPhotoStore store, CancellationToken cancellationToken) =>
            {
                var photo = await store.ReadAsync(id, (int)PropertyPhotoPolicy
                    .MaxBytesPerPhoto, cancellationToken);
                if (photo is null) return Results.NotFound();

                var contentType = ImageFormatDetector.DetectContentType(photo.Content);
                return contentType is null ? Results.NotFound() : Results.File(photo.Content, contentType);
            }).AllowAnonymous();
    }
}