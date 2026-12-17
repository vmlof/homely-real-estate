using Homely.Application.Abstractions.Email;
using Homely.Domain.Abstractions;
using Homely.Domain.Repositories;
using MediatR;

namespace Homely.Application.UseCases.Alerts.Delivery;

public sealed class SendPropertyAlertHandler(
    IAlertDeliveryRepository delivery,
    IPropertyAlertEmailRenderer renderer,
    IEmailSender sender,
    IPropertyAlertPhotoReader photos,
    IUnitOfWork unitOfWork,
    PropertyAlertDeliveryOptions options,
    TimeProvider clock) : IRequestHandler<SendPropertyAlertCommand>
{
    private const int ListingsPerEmail = 10;
    private const int InlineImageBudget = 8 * 1024 * 1024;
    private static readonly TimeSpan DeliveryTimeout = TimeSpan.FromMinutes(1);

    public async Task Handle(SendPropertyAlertCommand request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var alert = await delivery.GetForDeliveryAsync(request.AlertId, cancellationToken);
        if (alert is null || !alert.IsDue(now))
            return;

        var today = DateOnly.FromDateTime(now);
        var matches = await delivery.FindUnsentMatchesAsync(alert, today, ListingsPerEmail, cancellationToken);
        if (matches.Count == 0)
            return;

        var reservationId = Guid.NewGuid();
        now = clock.GetUtcNow().UtcDateTime;
        if (!await delivery.TryReserveAsync(alert, reservationId, now, now.AddMinutes(5), cancellationToken))
            return;

        using var timeout = new CancellationTokenSource(DeliveryTimeout, clock);
        using var sendCancellation = CancellationTokenSource.CreateLinkedTokenSource(timeout.Token, cancellationToken);
        var sendToken = sendCancellation.Token;
        var listings = new List<PropertyAlertListing>(matches.Count);
        var inlineImages = new List<EmailInlineImage>();
        var imageBudget = InlineImageBudget;
        foreach (var property in matches)
        {
            var photoId = property.PhotoIds.FirstOrDefault();
            var image = photoId == Guid.Empty || imageBudget == 0
                ? null
                : await photos.ReadAsync(photoId, imageBudget, sendToken);
            if (image is not null)
            {
                inlineImages.Add(image);
                imageBudget -= image.Content.Length;
            }

            listings.Add(new PropertyAlertListing(
                property.Name, property.Location.City, property.PricePerMonth, property.Beds,
                property.IsPetsAllowed, property.IsParkingIncluded,
                new Uri(options.FrontendBaseUrl, $"/search/{property.Id}"),
                image is null ? null : new Uri($"cid:{image.ContentId}"), property.Name));
        }

        var reserved = await delivery.GetReservedAsync(alert, reservationId,
            clock.GetUtcNow().UtcDateTime + DeliveryTimeout, sendToken);
        if (reserved is null)
            return;

        var email = new PropertyAlertEmail(
            reserved.Tenant.User.Email, today, [], listings,
            [new PropertyAlertSearch(alert.City, alert.MaxMonthlyRent, alert.MinimumBedRooms,
                alert.IsPetAllowed, alert.IsParkingIncluded, alert.Frequency)],
            new Uri(options.FrontendBaseUrl, "/tenants/alerts"));
        var message = renderer.Render(email) with { InlineImages = inlineImages };
        await sender.SendAsync(message, sendToken);

        reserved.MarkAsTriggered(clock.GetUtcNow().UtcDateTime);
        delivery.RecordDelivery(reserved.Id, matches);
        await unitOfWork.CommitAsync(cancellationToken);
    }
}
