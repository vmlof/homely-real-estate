using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Properties.GetById;

public sealed record GetPropertyQuery(int Id) : IRequest<Result<PropertyResponse>>;
