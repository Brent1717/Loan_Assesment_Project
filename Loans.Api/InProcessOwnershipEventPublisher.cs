using Loans.Domain.Core;
using Loans.Domain.Logic;

namespace Loans.Api;

public sealed class InProcessOwnershipEventPublisher(
    OwnershipDataReceivedHandler handler,
    InMemoryAllocationStore store) : IOwnershipEventPublisher
{
    public void Publish(OwnershipDataReceived received) => Publish(handler.Handle(received));

    public void Publish(OwnershipAllocated allocated) => store.Save(allocated);
}
