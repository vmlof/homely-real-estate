using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetResidenceDetail;

public sealed record GetResidenceDetailQuery(int LeaseId) : IRequest<Result<ResidenceDetail>>;
