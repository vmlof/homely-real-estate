using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetByProperty;

public sealed record GetLeasesByPropertyQuery(int Id) : IRequest<Result<List<LeaseOverview>>>;
