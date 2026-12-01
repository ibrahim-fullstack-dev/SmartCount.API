
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Banking;

public class BankStatement : AuditableEntity
{
    public int BankAccountId { get; private set; }

    public string StatementNumber { get; private set; } = null!;

    public decimal OpeningBalance { get; private set; }
    public decimal ClosingBalance { get; private set; }

    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    private BankStatement() { }

    private BankStatement(int bankAccountId,decimal openingBalance,decimal closingBalance,DateTime startDate,DateTime endDate,string statementNumber)
    {
        BankAccountId = bankAccountId;
        OpeningBalance = openingBalance;
        ClosingBalance = closingBalance;
        StartDate = startDate;
        EndDate = endDate;
        StatementNumber = statementNumber;
    }

    public static BankStatement Create(int bankAccountId,decimal openingBalance,decimal closingBalance,DateTime startDate,DateTime endDate,string statementNumber)
    {
        Guard.AgainstInvalidId(bankAccountId, nameof(bankAccountId));

        statementNumber = ValidateStatementNumber(statementNumber);

        Guard.AgainstInvalidDateRange(startDate,endDate,nameof(StartDate),nameof(EndDate));

        return new BankStatement(bankAccountId,openingBalance,closingBalance,startDate.Date,endDate.Date,statementNumber);
    }

    private static string ValidateStatementNumber(string statementNumber)
    {
        Guard.AgainstNullOrWhiteSpace(
            statementNumber, nameof(StatementNumber));

        statementNumber = statementNumber.Trim();

        Guard.AgainstMaxLength(
            statementNumber, 36, nameof(StatementNumber));

        return statementNumber;
    }

}
