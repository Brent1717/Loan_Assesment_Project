namespace Loans.Domain.Core;

public interface IOwnershipSource
{
    IReadOnlyList<OwnershipRow> GetRows();
}
