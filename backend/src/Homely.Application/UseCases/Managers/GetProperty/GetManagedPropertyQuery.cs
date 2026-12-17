using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetProperty;

public sealed record GetManagedPropertyQuery(int Id) : IRequest<Result<PropertyResponse>>;
