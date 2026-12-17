using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Managers.UpdatePropertyPrice;

public sealed record UpdateManagerPropertyPriceCommand(int PropertyId, decimal PricePerMonth) : IRequest<Result>;
