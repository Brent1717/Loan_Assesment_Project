using System.Globalization;
using Loans.Domain.Core;

namespace Loans.Api;

public sealed record OwnershipResponse(IReadOnlyList<int> Periods, IReadOnlyList<OwnershipRowDto> Rows)
{
    public static OwnershipResponse FromRows(IReadOnlyList<OwnershipRow> rows)
    {
        var periods = rows.SelectMany(row => row.Balances.Keys).Distinct().OrderDescending().ToArray();
        var responseRows = rows.Select(row => new OwnershipRowDto(
            row.LoanId,
            row.StartDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            row.Owner,
            row.Balances)).ToArray();

        return new OwnershipResponse(periods, responseRows);
    }
}
