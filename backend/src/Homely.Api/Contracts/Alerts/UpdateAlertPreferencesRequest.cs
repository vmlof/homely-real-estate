using Homely.Domain.Enums;

namespace Homely.Api.Contracts.Alerts;

public sealed record UpdateAlertPreferencesRequest(AlertFrequency? Frequency, bool? IsActive);
