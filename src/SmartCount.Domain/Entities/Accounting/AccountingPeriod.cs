
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Accounting;

public class AccountingPeriod : AuditableEntity
{
    public int FiscalYearId { get; private set; }

    public int PeriodNumber { get; private set; }

    public DateTime StartDate { get; private set; }

    public DateTime EndDate { get; private set; }

    public bool IsClosed { get; private set; }

    public FiscalYear FiscalYear { get; private set; } = null!;

    private AccountingPeriod()
    {
    }

    private AccountingPeriod(int fiscalYearId,int periodNumber,DateTime startDate,DateTime endDate)
    {
        FiscalYearId = fiscalYearId;
        PeriodNumber = periodNumber;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        IsClosed = false;
    }

    public static AccountingPeriod Create(int fiscalYearId,int periodNumber,DateTime startDate,DateTime endDate)
    {
        Guard.AgainstInvalidId(fiscalYearId, nameof(fiscalYearId));

        Guard.AgainstPositiveNumber(periodNumber, nameof(periodNumber));

        Guard.AgainstInvalidDateRange(
            startDate,
            endDate,
            nameof(StartDate),
            nameof(EndDate));

        return new AccountingPeriod(
            fiscalYearId,
            periodNumber,
            startDate,
            endDate);
    }

    public void Close()
    {
        if (IsClosed)
        {
            throw new InvalidOperationException(
                "Accounting period is already closed.");
        }

        IsClosed = true;
    }

    public void Reopen()
    {
        if (!IsClosed)
        {
            throw new InvalidOperationException(
                "Accounting period is not closed.");
        }

        IsClosed = false;
    }
}
