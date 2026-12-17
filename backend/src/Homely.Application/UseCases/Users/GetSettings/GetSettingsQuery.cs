using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Users.GetSettings;

public sealed record GetSettingsQuery : IRequest<Result<GetSettingsResponse>>;
