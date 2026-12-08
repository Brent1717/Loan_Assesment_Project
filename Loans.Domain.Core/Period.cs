namespace Loans.Domain.Core;

public static class Period
{
    public static int FromDate(DateOnly date) => date.Year * 100 + date.Month;
}
