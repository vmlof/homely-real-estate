using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Applications.Deny;

public sealed record DenyApplicationCommand(int ApplicationId) : IRequest<Result>;
