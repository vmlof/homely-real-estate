using Homely.Domain.Common;
using MediatR;

namespace Homely.Application.UseCases.Tenants.GetExpenses;

public sealed record GetExpensesQuery(int? LeaseId) : IRequest<Result<ExpensesResponse>>;
