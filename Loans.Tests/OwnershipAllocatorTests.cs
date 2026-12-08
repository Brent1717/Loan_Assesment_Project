using Loans.Api;
using Loans.Domain.Core;
using Loans.Domain.Logic;

namespace Loans.Tests;

public sealed class OwnershipAllocatorTests
{
    [Fact]
    public void Allocate_MatchesEveryPdfRowAndBalance()
    {
        var input = new SampleOwnershipSource().GetRows();
        var expected = new OwnershipRow[]
        {
            new("A123456", new DateOnly(2019, 8, 1), "Originator A", new Dictionary<int, decimal> { [201908] = 4500m }),
            new("A123456", new DateOnly(2019, 9, 1), "Servicer A", new Dictionary<int, decimal> { [201911] = 6000m, [201910] = 7000m, [201909] = 8000m }),
            new("A123456", new DateOnly(2019, 12, 1), "Servicer B", new Dictionary<int, decimal> { [202001] = 4000m, [201912] = 5000m }),
            new("A123456", new DateOnly(2020, 2, 1), "Servicer C", new Dictionary<int, decimal> { [202004] = 1000m, [202003] = 2000m, [202002] = 3000m }),
            new("H789012", new DateOnly(2020, 1, 1), "Originator B", new Dictionary<int, decimal> { [202004] = 5000m, [202003] = 6000m, [202002] = 7000m, [202001] = 8000m }),
            new("M345678", new DateOnly(2019, 9, 1), "Originator C", new Dictionary<int, decimal> { [201910] = 9000m, [201909] = 10000m }),
            new("M345678", new DateOnly(2019, 11, 1), "Servicer E", new Dictionary<int, decimal> { [202001] = 6000m, [201912] = 7000m, [201911] = 8000m }),
            new("M345678", new DateOnly(2020, 2, 1), "Originator C", new Dictionary<int, decimal> { [202004] = 3000m, [202003] = 4000m, [202002] = 5000m }),
        };
        var suppliedLoanPeriods = LoanPeriods(input).Distinct().Order().ToArray();

        var actual = new OwnershipAllocator().Allocate(input);

        AssertRows(expected, actual);
        Assert.Equal(21, actual.Sum(row => row.Balances.Count));
        Assert.Equal(suppliedLoanPeriods, LoanPeriods(actual).Order().ToArray());
    }

    [Fact]
    public void Allocate_AssignsTransferMonthToIncomingOwnerWithoutMutatingInput()
    {
        var transferHistory = new Dictionary<int, decimal> { [201912] = 100m, [202001] = 80m };
        var sparseHistory = new Dictionary<int, decimal> { [201912] = 99m, [202003] = 0m, [202005] = 42.75m };
        var firstOwner = new OwnershipRow("Z", new DateOnly(2019, 12, 1), "First", transferHistory);
        var incomingOwner = new OwnershipRow("Z", new DateOnly(2020, 1, 15), "Incoming", transferHistory);
        var emptyWindow = new OwnershipRow("A", new DateOnly(2020, 1, 1), "First", sparseHistory);
        var latestOwner = new OwnershipRow("A", new DateOnly(2020, 3, 1), "Latest", sparseHistory);
        OwnershipRow[] input = [incomingOwner, latestOwner, firstOwner, emptyWindow];
        var originalOrder = input.ToArray();
        var originalTransferHistory = transferHistory.OrderBy(balance => balance.Key).ToArray();
        var originalSparseHistory = sparseHistory.OrderBy(balance => balance.Key).ToArray();
        OwnershipRow[] expected =
        [
            firstOwner with { Balances = new Dictionary<int, decimal> { [201912] = 100m } },
            incomingOwner with { Balances = new Dictionary<int, decimal> { [202001] = 80m } },
            emptyWindow with { Balances = new Dictionary<int, decimal>() },
            latestOwner with { Balances = new Dictionary<int, decimal> { [202003] = 0m, [202005] = 42.75m } },
        ];

        var actual = new OwnershipAllocator().Allocate(input);

        AssertRows(expected, actual);
        Assert.Equal(originalOrder, input);
        Assert.Equal(originalTransferHistory, transferHistory.OrderBy(balance => balance.Key).ToArray());
        Assert.Equal(originalSparseHistory, sparseHistory.OrderBy(balance => balance.Key).ToArray());
    }

    [Fact]
    public void Allocate_ReturnsNoRowsForEmptyInput()
    {
        var actual = new OwnershipAllocator().Allocate([]);

        Assert.Empty(actual);
    }

    private static void AssertRows(IReadOnlyList<OwnershipRow> expected, IReadOnlyList<OwnershipRow> actual)
    {
        Assert.Equal(expected.Count, actual.Count);
        for (var i = 0; i < expected.Count; i++)
        {
            var expectedRow = expected[i];
            var actualRow = actual[i];
            Assert.Equal((expectedRow.LoanId, expectedRow.StartDate, expectedRow.Owner),
                (actualRow.LoanId, actualRow.StartDate, actualRow.Owner));
            Assert.Equal(expectedRow.Balances.OrderBy(balance => balance.Key).ToArray(),
                actualRow.Balances.OrderBy(balance => balance.Key).ToArray());
        }
    }

    private static IEnumerable<(string LoanId, int Period)> LoanPeriods(IEnumerable<OwnershipRow> rows) =>
        rows.SelectMany(row => row.Balances.Keys.Select(period => (row.LoanId, period)));
}
