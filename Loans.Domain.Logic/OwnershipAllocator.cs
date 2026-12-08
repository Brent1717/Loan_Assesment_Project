using System.Collections.ObjectModel;
using Loans.Domain.Core;

namespace Loans.Domain.Logic;

public sealed class OwnershipAllocator : IOwnershipAllocator
{
    public IReadOnlyList<OwnershipRow> Allocate(IReadOnlyList<OwnershipRow> rows)
    {
        var result = new List<OwnershipRow>(rows.Count);

        foreach (var loan in rows.GroupBy(row => row.LoanId))
        {
            var ownershipRows = loan.OrderBy(row => row.StartDate).ToArray();

            for (var i = 0; i < ownershipRows.Length; i++)
            {
                var current = ownershipRows[i];
                var start = Period.FromDate(current.StartDate);
                int? end = i + 1 < ownershipRows.Length
                    ? Period.FromDate(ownershipRows[i + 1].StartDate)
                    : null;
                var retained = new Dictionary<int, decimal>();

                foreach (var (period, balance) in current.Balances)
                {
                    if (period >= start && (end is null || period < end.Value))
                    {
                        retained.Add(period, balance);
                    }
                }

                result.Add(current with { Balances = new ReadOnlyDictionary<int, decimal>(retained) });
            }
        }

        return result.AsReadOnly();
    }
}
