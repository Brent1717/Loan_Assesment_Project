namespace Loans.Domain.Core;

public sealed record OwnershipRow(
    string LoanId,
    DateOnly StartDate,
    string Owner,
    IReadOnlyDictionary<int, decimal> Balances);
