namespace Loans.Domain.Core;

public interface IOwnershipAllocator
{
    IReadOnlyList<OwnershipRow> Allocate(IReadOnlyList<OwnershipRow> rows);
}
