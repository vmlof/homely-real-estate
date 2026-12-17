using Homely.Domain.Common;
using Homely.Domain.Enums;
using MediatR;

namespace Homely.Application.UseCases.Auth.Register;

public sealed record RegisterCommand(
    string UserName,
    string Email,
    string PhoneNumber,
    string PassWord,
    string ConfirmPassword,
    Role Role) : IRequest<Result>;