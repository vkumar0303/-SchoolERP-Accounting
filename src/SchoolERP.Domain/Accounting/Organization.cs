using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class Organization : Entity
{
    public string Name { get; private set; }
    public string? LegalName { get; private set; }
    public string? PAN { get; private set; }
    public string? GSTIN { get; private set; }
    public string? Address { get; private set; }
    public string BaseCurrency { get; private set; }
    public int FiscalYearStartMonth { get; private set; }

    private readonly List<Branch> _branches = new();
    public IReadOnlyCollection<Branch> Branches => _branches.AsReadOnly();

    private readonly List<FinancialYear> _financialYears = new();
    public IReadOnlyCollection<FinancialYear> FinancialYears => _financialYears.AsReadOnly();

    private readonly List<AccountGroup> _accountGroups = new();
    public IReadOnlyCollection<AccountGroup> AccountGroups => _accountGroups.AsReadOnly();

    private readonly List<LedgerAccount> _ledgerAccounts = new();
    public IReadOnlyCollection<LedgerAccount> LedgerAccounts => _ledgerAccounts.AsReadOnly();

    public Organization(string name, string baseCurrency = "INR", int fiscalYearStartMonth = 4)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Organization name cannot be blank.");

        if (string.IsNullOrWhiteSpace(baseCurrency))
            throw new DomainException("Base currency cannot be blank.");

        if (fiscalYearStartMonth < 1 || fiscalYearStartMonth > 12)
            throw new DomainException("Fiscal year start month must be between 1 and 12.");

        Name = name.Trim();
        BaseCurrency = baseCurrency.Trim();
        FiscalYearStartMonth = fiscalYearStartMonth;
    }

    public void UpdateDetails(string? legalName, string? pan, string? gstin, string? address)
    {
        LegalName = legalName?.Trim();
        PAN = pan?.Trim();
        GSTIN = gstin?.Trim();
        Address = address?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public Branch AddBranch(string name, string code)
    {
        var trimmedCode = code?.Trim() ?? string.Empty;
        
        if (_branches.Any(b => b.Code.Equals(trimmedCode, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Branch code '{trimmedCode}' already exists in this organization.");

        var branch = new Branch(Id, name, code!);
        _branches.Add(branch);
        UpdatedAt = DateTimeOffset.UtcNow;
        return branch;
    }

    public FinancialYear AddFinancialYear(string name, DateOnly startDate, DateOnly endDate)
    {
        if (_financialYears.Any(fy => startDate <= fy.EndDate && endDate >= fy.StartDate))
            throw new DomainException("Financial year overlaps with an existing financial year.");

        var fy = new FinancialYear(Id, name, startDate, endDate);
        _financialYears.Add(fy);
        UpdatedAt = DateTimeOffset.UtcNow;
        return fy;
    }

    public AccountGroup AddRootAccountGroup(string code, string name, string? description, AccountType accountType)
    {
        var trimmedCode = code?.Trim() ?? string.Empty;
        if (_accountGroups.Any(ag => ag.Code.Equals(trimmedCode, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Account group code '{trimmedCode}' already exists in this organization.");

        var group = new AccountGroup(Id, code!, name, description, accountType, null);
        _accountGroups.Add(group);
        UpdatedAt = DateTimeOffset.UtcNow;
        return group;
    }

    public AccountGroup AddChildAccountGroup(AccountGroup parentGroup, string code, string name, string? description)
    {
        if (parentGroup == null)
            throw new ArgumentNullException(nameof(parentGroup));

        if (parentGroup.OrganizationId != Id)
            throw new DomainException("Parent account group belongs to a different organization.");

        if (!parentGroup.IsActive)
            throw new DomainException("Cannot create a child group under an inactive parent group.");

        var trimmedCode = code?.Trim() ?? string.Empty;
        if (_accountGroups.Any(ag => ag.Code.Equals(trimmedCode, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Account group code '{trimmedCode}' already exists in this organization.");

        var group = new AccountGroup(Id, code!, name, description, parentGroup.AccountType, parentGroup.Id);
        _accountGroups.Add(group);
        UpdatedAt = DateTimeOffset.UtcNow;
        return group;
    }

    public LedgerAccount AddLedgerAccount(AccountGroup accountGroup, string accountCode, string name, string? description, bool isControlAccount, bool allowDirectPosting, AccountNature accountNature = AccountNature.Standard)
    {
        if (accountGroup == null)
            throw new ArgumentNullException(nameof(accountGroup));

        if (accountGroup.OrganizationId != Id)
            throw new DomainException("Account group belongs to a different organization.");

        if (!accountGroup.IsActive)
            throw new DomainException("Cannot create a ledger account under an inactive account group.");

        var trimmedCode = accountCode?.Trim() ?? string.Empty;
        if (_ledgerAccounts.Any(la => la.AccountCode.Equals(trimmedCode, StringComparison.OrdinalIgnoreCase)))
            throw new DomainException($"Ledger account code '{trimmedCode}' already exists in this organization.");

        var ledgerAccount = new LedgerAccount(Id, accountGroup.Id, accountCode!, name, description, accountGroup.AccountType, isControlAccount, allowDirectPosting, accountNature);
        _ledgerAccounts.Add(ledgerAccount);
        UpdatedAt = DateTimeOffset.UtcNow;
        return ledgerAccount;
    }
}
