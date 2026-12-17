using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Users.UpdateSettings;

public sealed record UpdateSettingsCommand(
    string? Name,
    string? Email,
    string? PhoneNumber,
    string? CurrentPassword,
    string? NewPassword,
    string? ConfirmPassword)
    : IRequest<Result<UpdateSettingsResponse>>;