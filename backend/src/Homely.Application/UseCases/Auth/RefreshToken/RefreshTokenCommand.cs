using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Auth.RefreshToken;

public sealed record RefreshTokenCommand(string? RefreshToken) : IRequest<Result<LoginResponse>>;
