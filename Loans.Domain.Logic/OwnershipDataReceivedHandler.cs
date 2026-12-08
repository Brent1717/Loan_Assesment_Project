using Loans.Domain.Core;

namespace Loans.Domain.Logic;

public sealed class OwnershipDataReceivedHandler(IOwnershipAllocator allocator)
{
    public OwnershipAllocated Handle(OwnershipDataReceived received) =>
        new(allocator.Allocate(received.Rows));
}
