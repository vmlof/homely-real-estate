using Homely.Application.Common.DTOs;
using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Leases.GetByUser;

public sealed record GetLeasesByUserQuery(int Id) : IRequest<Result<List<LeaseResponse>>>;
