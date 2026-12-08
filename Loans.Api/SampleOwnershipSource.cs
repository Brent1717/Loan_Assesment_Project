using System.Collections.ObjectModel;
using Loans.Domain.Core;

namespace Loans.Api;

public sealed class SampleOwnershipSource : IOwnershipSource
{
    private readonly IReadOnlyList<OwnershipRow> _rows;

    public SampleOwnershipSource()
    {
        var a123456 = new ReadOnlyDictionary<int, decimal>(new Dictionary<int, decimal>
        {
            [202004] = 1000m,
            [202003] = 2000m,
            [202002] = 3000m,
            [202001] = 4000m,
            [201912] = 5000m,
            [201911] = 6000m,
            [201910] = 7000m,
            [201909] = 8000m,
            [201908] = 4500m,
        });

        var h789012 = new ReadOnlyDictionary<int, decimal>(new Dictionary<int, decimal>
        {
            [202004] = 5000m,
            [202003] = 6000m,
            [202002] = 7000m,
            [202001] = 8000m,
        });

        var m345678 = new ReadOnlyDictionary<int, decimal>(new Dictionary<int, decimal>
        {
            [202004] = 3000m,
            [202003] = 4000m,
            [202002] = 5000m,
            [202001] = 6000m,
            [201912] = 7000m,
            [201911] = 8000m,
            [201910] = 9000m,
            [201909] = 10000m,
        });

        _rows = Array.AsReadOnly<OwnershipRow>(
        [
            new("A123456", new DateOnly(2019, 8, 1), "Originator A", a123456),
            new("A123456", new DateOnly(2019, 9, 1), "Servicer A", a123456),
            new("A123456", new DateOnly(2019, 12, 1), "Servicer B", a123456),
            new("A123456", new DateOnly(2020, 2, 1), "Servicer C", a123456),
            new("H789012", new DateOnly(2020, 1, 1), "Originator B", h789012),
            new("M345678", new DateOnly(2019, 9, 1), "Originator C", m345678),
            new("M345678", new DateOnly(2019, 11, 1), "Servicer E", m345678),
            new("M345678", new DateOnly(2020, 2, 1), "Originator C", m345678),
        ]);
    }

    public IReadOnlyList<OwnershipRow> GetRows() => _rows;
}
