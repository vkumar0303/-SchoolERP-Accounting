using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class FinancialYear : Entity
{
    public Guid OrganizationId { get; private set; }
    public string Name { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public FinancialYearStatus Status { get; private set; }

    private readonly List<AccountingPeriod> _periods = new();
    public IReadOnlyCollection<AccountingPeriod> Periods => _periods.AsReadOnly();

    public FinancialYear(Guid organizationId, string name, DateOnly startDate, DateOnly endDate)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId must not be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Financial year name cannot be blank.");

        if (startDate >= endDate)
            throw new DomainException("StartDate must be strictly before EndDate.");

        OrganizationId = organizationId;
        Name = name.Trim();
        StartDate = startDate;
        EndDate = endDate;
        Status = FinancialYearStatus.Open;
    }

    public void BeginClosing()
    {
        if (Status != FinancialYearStatus.Open)
            throw new DomainException("Only an Open financial year can begin closing.");

        Status = FinancialYearStatus.Closing;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Close()
    {
        if (Status != FinancialYearStatus.Closing)
            throw new DomainException("Financial year must be in Closing state before it can be Closed.");

        if (_periods.Count == 0)
            throw new DomainException("Cannot close a financial year that has no periods.");

        if (_periods.Any(p => p.Status != AccountingPeriodStatus.Closed))
            throw new DomainException("Cannot close financial year because one or more periods are not closed.");

        Status = FinancialYearStatus.Closed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public AccountingPeriod AddPeriod(string name, DateOnly startDate, DateOnly endDate)
    {
        if (Status != FinancialYearStatus.Open)
            throw new DomainException("Periods can only be added to an Open financial year.");

        if (startDate < StartDate || endDate > EndDate)
            throw new DomainException("Accounting period must fall completely inside the FinancialYear.");

        if (_periods.Any(p => startDate <= p.EndDate && endDate >= p.StartDate))
            throw new DomainException("Accounting period overlaps with an existing period.");

        var period = new AccountingPeriod(Id, name, startDate, endDate);
        _periods.Add(period);
        UpdatedAt = DateTimeOffset.UtcNow;
        return period;
    }
}
