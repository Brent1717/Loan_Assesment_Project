namespace Loans.Api;

public sealed record OwnershipRowDto(
    string LoanId,
    string StartDate,
    string Owner,
    IReadOnlyDictionary<int, decimal> Balances);
