using Loans.Domain.Core;

namespace Loans.Api;

public sealed class InMemoryAllocationStore
{
    private OwnershipAllocated? _latest;

    public void Save(OwnershipAllocated allocated) => _latest = allocated;

    public OwnershipAllocated GetLatest() =>
        _latest ?? throw new InvalidOperationException("No ownership allocation has completed.");
}
