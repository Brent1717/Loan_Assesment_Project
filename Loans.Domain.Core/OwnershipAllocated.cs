namespace Loans.Domain.Core;

public sealed record OwnershipAllocated(IReadOnlyList<OwnershipRow> Rows);
