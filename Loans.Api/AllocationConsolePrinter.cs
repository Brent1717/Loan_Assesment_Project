using System.Globalization;
using Loans.Domain.Core;

namespace Loans.Api;

public static class AllocationConsolePrinter
{
    public static void Print(IReadOnlyList<OwnershipRow> rows, TextWriter writer)
    {
        var table = OwnershipResponse.FromRows(rows);
        var headers = new[] { "Loan", "Start date", "Owner" };
        writer.WriteLine(string.Join('\t', headers.Concat(table.Periods.Select(
            period => "f" + period.ToString(CultureInfo.InvariantCulture)))));

        foreach (var row in table.Rows)
        {
            var identity = new[] { row.LoanId, row.StartDate, row.Owner };
            var balances = table.Periods.Select(period => row.Balances.TryGetValue(period, out var balance)
                ? balance.ToString(CultureInfo.InvariantCulture)
                : string.Empty);
            writer.WriteLine(string.Join('\t', identity.Concat(balances)));
        }
    }
}
