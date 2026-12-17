using Homely.Application.Abstractions.Photos;
using Homely.Application.UseCases.Properties.Create;
using Homely.Domain.Enums;
using Xunit;

namespace Homely.Application.UnitTests;

public sealed class CreatePropertyValidatorTests
{
    private const long FiveMiB = 5L * 1024 * 1024;

    [Theory]
    [InlineData(7, FiveMiB, true)]
    [InlineData(8, FiveMiB, false)]
    [InlineData(1, FiveMiB + 1, false)]
    [InlineData(1, 0, false)]
    public async Task EnforcesPhotoCountAndFileSize(int count, long fileBytes, bool expected)
    {
        var photos = Enumerable.Range(0, count)
            .Select(index => (IUploadedFile)new Photo($"photo-{index}.jpg", fileBytes))
            .ToArray();
        var command = new CreatePropertyCommand(
            "Garden Apartment", "Description", 1200, 900, 40, false, true, 2, 1, 650,
            PropertyType.Apartment, [Amenity.Parking], [HighLight.Heating],
            "Main Street", "Austin", "TX", "United States", "78701", 30, -97, photos);

        var validation = await new CreatePropertyValidator().ValidateAsync(command);

        Assert.Equal(expected, validation.IsValid);
        Assert.All(validation.Errors, error => Assert.StartsWith("Photos", error.PropertyName));
    }

    [Theory]
    [InlineData(null, 0d, "Latitude")]
    [InlineData(0d, null, "Longitude")]
    [InlineData(0d, 0d, null)]
    public async Task RequiresCoordinatesAndAcceptsZero(double? latitude, double? longitude, string? missingField)
    {
        var command = new CreatePropertyCommand(
            "Garden Apartment", "Description", 1200, 900, 40, false, true, 2, 1, 650,
            PropertyType.Apartment, [Amenity.Parking], [HighLight.Heating],
            "Main Street", "Austin", "TX", "United States", "78701", latitude, longitude, []);

        var validation = await new CreatePropertyValidator().ValidateAsync(command);

        if (missingField is null)
            Assert.True(validation.IsValid);
        else
            Assert.Equal(missingField, Assert.Single(validation.Errors).PropertyName);
    }

    private sealed record Photo(string FileName, long Length) : IUploadedFile
    {
        public Stream OpenReadStream() => throw new NotSupportedException();
    }
}
