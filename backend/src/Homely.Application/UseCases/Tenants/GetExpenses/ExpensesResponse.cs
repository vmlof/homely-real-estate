namespace Homely.Application.UseCases.Tenants.GetExpenses;

public sealed record ExpenseLeaseResponse(
    int LeaseId,
    string PropertyName,
    decimal MonthlyRent);

public sealed record ExpensesResponse(
    IReadOnlyList<ExpenseLeaseResponse> Leases,
    ExpenseLeaseResponse? SelectedLease);
