namespace Loans.Domain.Core;

public sealed record OwnershipDataReceived(IReadOnlyList<OwnershipRow> Rows);
