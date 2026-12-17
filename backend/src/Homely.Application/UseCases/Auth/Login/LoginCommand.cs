using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<LoginResponse>>;
