namespace Loans.Domain.Core;

public interface IOwnershipEventPublisher
{
    void Publish(OwnershipDataReceived received);
    void Publish(OwnershipAllocated allocated);
}
