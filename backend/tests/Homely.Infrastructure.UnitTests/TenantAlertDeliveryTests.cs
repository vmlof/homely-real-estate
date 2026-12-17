using Homely.Application.Abstractions.Email;
using Homely.Application.UseCases.Alerts.Delivery;
using Homely.Domain.Abstractions;
using Homely.Domain.Entities;
using Homely.Domain.Enums;
using Homely.Domain.Repositories;
using Homely.Infrastructure.Email;
using Xunit;

namespace Homely.Infrastructure.UnitTests;

public sealed class TenantAlertDeliveryTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 12, 16, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task IncludesTheListingPhotoAndRecordsDeliveryAfterSmtpAccepts()
    {
        var dependencies = new DeliveryDependencies();

        await dependencies.SendAsync();

        var message = Assert.IsType<EmailMessage>(dependencies.Message);
        Assert.Equal("account@example.test", message.To);
        var photo = Assert.Single(message.InlineImages);
        Assert.Contains($"""src="cid:{photo.ContentId}" """, message.HtmlBody);
        Assert.Contains("https://homely.example/search/7", message.HtmlBody);
        Assert.Contains("https://homely.example/tenants/alerts", message.HtmlBody);
        Assert.Equal(new[] { 7 }, dependencies.DeliveredIds);
        Assert.Equal(Now.UtcDateTime, dependencies.Alert.LastTriggeredAt);
        Assert.True(dependencies.Committed);
    }

    [Fact]
    public async Task SmtpFailureDoesNotRecordDelivery()
    {
        var dependencies = new DeliveryDependencies { RejectMessage = true };

        await Assert.ThrowsAsync<IOException>(dependencies.SendAsync);

        Assert.Empty(dependencies.DeliveredIds);
        Assert.Null(dependencies.Alert.LastTriggeredAt);
        Assert.False(dependencies.Committed);
    }

    private sealed class DeliveryDependencies : IAlertDeliveryRepository, IPropertyAlertPhotoReader,
        IEmailSender, IUnitOfWork
    {
        private readonly Guid _photoId = Guid.NewGuid();
        private readonly Property _property;

        public DeliveryDependencies()
        {
            Alert = Alert.Create(1, "Pasadena", 2500m, 2, true, false, AlertFrequency.Instant, "old@example.test").Value;
            var tenant = Tenant.Create(1, "Demo Tenant", "5125550100").Value;
            var user = User.Create("account@example.test", "hash", Role.Tenant).Value;
            typeof(Tenant).GetProperty(nameof(Tenant.User))!.SetValue(tenant, user);
            typeof(Alert).GetProperty(nameof(Alert.Tenant))!.SetValue(Alert, tenant);

            var location = Location.Create("Main Street", "Pasadena", "CA", "US", "91101", 34, -118).Value;
            _property = Property.Create("Garden Apartment", "Description", 1200, 900, 40,
                true, false, 2, 1, 650, PropertyType.Apartment, [Amenity.PetsAllowed],
                [HighLight.GreatView], [_photoId], location, 1, Now.AddMonths(-1)).Value;
            typeof(Property).GetProperty(nameof(Property.Id))!.SetValue(_property, 7);
        }

        public Alert Alert { get; }
        public EmailMessage? Message { get; private set; }
        public bool RejectMessage { get; init; }
        public bool Committed { get; private set; }
        public IReadOnlyList<int> DeliveredIds { get; private set; } = [];

        public Task SendAsync() => new SendPropertyAlertHandler(
                this, new PropertyAlertEmailRenderer(), this, this, this,
                new PropertyAlertDeliveryOptions(new Uri("https://homely.example")), new FixedClock())
            .Handle(new SendPropertyAlertCommand(1), CancellationToken.None);

        public Task<Alert?> GetForDeliveryAsync(int id, CancellationToken cancellationToken) =>
            Task.FromResult<Alert?>(Alert);

        public Task<IReadOnlyList<Property>> FindUnsentMatchesAsync(
            Alert alert, DateOnly today, int limit, CancellationToken cancellationToken) =>
            Task.FromResult<IReadOnlyList<Property>>([_property]);

        public Task<bool> TryReserveAsync(
            Alert alert, Guid reservationId, DateTime nowUtc, DateTime expiresUtc, CancellationToken cancellationToken) =>
            Task.FromResult(true);

        public Task<Alert?> GetReservedAsync(
            Alert alert, Guid reservationId, DateTime expiresAfterUtc, CancellationToken cancellationToken) =>
            Task.FromResult<Alert?>(Alert);

        public void RecordDelivery(int alertId, IReadOnlyList<Property> properties) =>
            DeliveredIds = properties.Select(property => property.Id).ToArray();

        public Task<IReadOnlyList<int>> GetDueIdsAsync(
            int afterId, int limit, DateTime nowUtc, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<EmailInlineImage?> ReadAsync(Guid photoId, int maxBytes, CancellationToken cancellationToken)
        {
            Assert.Equal(_photoId, photoId);
            return Task.FromResult<EmailInlineImage?>(new("garden@example.test", "garden.png", [1, 2, 3]));
        }

        public Task SendAsync(EmailMessage message, CancellationToken cancellationToken)
        {
            Assert.Empty(DeliveredIds);
            Message = message;
            return RejectMessage ? Task.FromException(new IOException("SMTP unavailable")) : Task.CompletedTask;
        }

        public Task CommitAsync(CancellationToken cancellationToken)
        {
            Committed = true;
            return Task.CompletedTask;
        }
    }

    private sealed class FixedClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => Now;
    }
}
