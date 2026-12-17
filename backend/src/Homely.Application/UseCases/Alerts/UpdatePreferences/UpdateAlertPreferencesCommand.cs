using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Alerts.UpdatePreferences;

public sealed record UpdateAlertPreferencesCommand(
    int Id,
    AlertFrequency? Frequency,
    bool? IsActive)
    : IRequest<Result>;
