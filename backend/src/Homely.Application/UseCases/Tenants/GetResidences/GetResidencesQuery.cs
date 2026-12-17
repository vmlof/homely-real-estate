using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetResidences;

public sealed record GetResidencesQuery : IRequest<Result<List<ResidenceResponse>>>;
