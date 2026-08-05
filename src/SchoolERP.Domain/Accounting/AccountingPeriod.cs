using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class AccountingPeriod : Entity
{
    public Guid FinancialYearId { get; private set; }
    public string Name { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public AccountingPeriodStatus Status { get; private set; }

    internal AccountingPeriod(Guid financialYearId, string name, DateOnly startDate, DateOnly endDate)
    {
        if (financialYearId == Guid.Empty)
            throw new DomainException("FinancialYearId must not be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Accounting period name cannot be blank.");

        if (startDate > endDate)
            throw new DomainException("StartDate cannot be after EndDate.");

        FinancialYearId = financialYearId;
        Name = name.Trim();
        StartDate = startDate;
        EndDate = endDate;
        Status = AccountingPeriodStatus.Open;
    }

    public void Lock()
    {
        if (Status != AccountingPeriodStatus.Open)
            throw new DomainException("Only an Open period can be locked.");
            
        Status = AccountingPeriodStatus.Locked;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Close()
    {
        if (Status != AccountingPeriodStatus.Locked)
            throw new DomainException("Only a Locked period can be closed.");

        Status = AccountingPeriodStatus.Closed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
