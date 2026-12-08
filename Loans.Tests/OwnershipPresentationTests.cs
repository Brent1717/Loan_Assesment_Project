using System.Globalization;
using System.Text.Json;
using Loans.Api;
using Loans.Api.Controllers;
using Loans.Domain.Core;

namespace Loans.Tests;

public sealed class OwnershipPresentationTests
{
    [Fact]
    public void AllocationResponseAndTablePreserveMissingZeroAndFractionalBalances()
    {
        OwnershipRow[] rows =
        [
            new("A", new DateOnly(2019, 12, 1), "First", new Dictionary<int, decimal> { [201912] = 0m }),
            new("A", new DateOnly(2020, 1, 15), "Second", new Dictionary<int, decimal> { [202001] = 42.75m }),
        ];
        var previousCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");

        try
        {
            var store = new InMemoryAllocationStore();
            store.Save(new OwnershipAllocated(rows));
            var response = new AllocationsController(store).Get();
            var json = JsonSerializer.SerializeToElement(response, JsonSerializerOptions.Web);
            using var writer = new StringWriter();
            AllocationConsolePrinter.Print(rows, writer);

            Assert.Equal(new[] { 202001, 201912 },
                json.GetProperty("periods").EnumerateArray().Select(period => period.GetInt32()).ToArray());
            Assert.Collection(json.GetProperty("rows").EnumerateArray(),
                row => AssertJsonRow(row, "2019-12-01", "First", "201912", 0m),
                row => AssertJsonRow(row, "2020-01-15", "Second", "202001", 42.75m));
            Assert.Equal(string.Join(writer.NewLine,
                "Loan\tStart date\tOwner\tf202001\tf201912",
                "A\t2019-12-01\tFirst\t\t0",
                "A\t2020-01-15\tSecond\t42.75\t",
                ""), writer.ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = previousCulture;
        }
    }

    private static void AssertJsonRow(JsonElement row, string date, string owner, string period, decimal balance)
    {
        Assert.Equal("A", row.GetProperty("loanId").GetString());
        Assert.Equal(date, row.GetProperty("startDate").GetString());
        Assert.Equal(owner, row.GetProperty("owner").GetString());
        var cell = Assert.Single(row.GetProperty("balances").EnumerateObject());
        Assert.Equal(period, cell.Name);
        Assert.Equal(balance, cell.Value.GetDecimal());
    }
}
