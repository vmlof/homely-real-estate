using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Auth.Logout;

public sealed record LogoutCommand(string? RefreshToken) : IRequest<Result>;
