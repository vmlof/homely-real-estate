using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Managers.GetProperties;

public sealed record GetManagerPropertiesQuery : IRequest<Result<List<PropertyResponse>>>;
