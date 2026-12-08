using Loans.Api;
using Loans.Domain.Core;
using Loans.Domain.Logic;

namespace Loans.Tests;

public sealed class OwnershipEventFlowTests
{
    [Fact]
    public void Publish_StoresAllocationAndReplacesItWithSuccessfulEmptyBatch()
    {
        var store = new InMemoryAllocationStore();
        var publisher = new InProcessOwnershipEventPublisher(
            new OwnershipDataReceivedHandler(new OwnershipAllocator()), store);
        var row = new OwnershipRow("A", new DateOnly(2020, 1, 1), "Owner",
            new Dictionary<int, decimal> { [201912] = 100m, [202001] = 80m });

        Assert.Throws<InvalidOperationException>(() => store.GetLatest());

        publisher.Publish(new OwnershipDataReceived([row]));

        var allocatedRow = Assert.Single(store.GetLatest().Rows);
        Assert.Equal((row.LoanId, row.StartDate, row.Owner),
            (allocatedRow.LoanId, allocatedRow.StartDate, allocatedRow.Owner));
        Assert.Equal(new KeyValuePair<int, decimal>(202001, 80m), Assert.Single(allocatedRow.Balances));

        publisher.Publish(new OwnershipDataReceived([]));

        Assert.Empty(store.GetLatest().Rows);
    }

    [Fact]
    public void Publish_PropagatesAllocationFailureAndKeepsLastSuccessfulResult()
    {
        var store = new InMemoryAllocationStore();
        var failure = new InvalidOperationException("Allocation failed.");
        var allocator = new FailOnEmptyAllocator(failure);
        var publisher = new InProcessOwnershipEventPublisher(new OwnershipDataReceivedHandler(allocator), store);
        var row = new OwnershipRow("A", new DateOnly(2020, 1, 1), "Owner",
            new Dictionary<int, decimal> { [202001] = 80m });
        publisher.Publish(new OwnershipDataReceived([row]));
        var previous = store.GetLatest();

        var actual = Assert.Throws<InvalidOperationException>(
            () => publisher.Publish(new OwnershipDataReceived([])));

        Assert.Same(failure, actual);
        Assert.Same(previous, store.GetLatest());
    }

    private sealed class FailOnEmptyAllocator(InvalidOperationException failure) : IOwnershipAllocator
    {
        public IReadOnlyList<OwnershipRow> Allocate(IReadOnlyList<OwnershipRow> rows) =>
            rows.Count == 0 ? throw failure : rows;
    }
}
