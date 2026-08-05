using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public static class DefaultSchoolChartOfAccounts
{
    public static void ApplyTo(Organization organization)
    {
        // ASSETS
        var assets = organization.AddRootAccountGroup("1000", "Assets", "Assets", AccountType.Asset);
        
        var cashEquiv = organization.AddChildAccountGroup(assets, "1100", "Cash & Cash Equivalents", null);
        organization.AddLedgerAccount(cashEquiv, "1110", "Cash in Hand", null, isControlAccount: false, allowDirectPosting: true);

        var bankAccounts = organization.AddChildAccountGroup(assets, "1200", "Bank Accounts", null);
        var paymentClearing = organization.AddChildAccountGroup(assets, "1250", "Payment Clearing Accounts", null);
        
        var studentRec = organization.AddChildAccountGroup(assets, "1300", "Student Receivables", null);
        organization.AddLedgerAccount(studentRec, "1310", "Academic Fee Receivable", null, isControlAccount: true, allowDirectPosting: false);
        organization.AddLedgerAccount(studentRec, "1320", "Transport Fee Receivable", null, isControlAccount: true, allowDirectPosting: false);
        organization.AddLedgerAccount(studentRec, "1330", "Hostel Fee Receivable", null, isControlAccount: true, allowDirectPosting: false);
        organization.AddLedgerAccount(studentRec, "1390", "Other Student Receivable", null, isControlAccount: true, allowDirectPosting: false);

        var empAdv = organization.AddChildAccountGroup(assets, "1400", "Employee Advances", null);
        organization.AddLedgerAccount(empAdv, "1410", "Employee Advances", null, isControlAccount: true, allowDirectPosting: false);

        var vendorAdv = organization.AddChildAccountGroup(assets, "1500", "Vendor Advances", null);
        organization.AddLedgerAccount(vendorAdv, "1510", "Vendor Advances", null, isControlAccount: true, allowDirectPosting: false);

        var depositsPaid = organization.AddChildAccountGroup(assets, "1600", "Deposits Paid", null);
        organization.AddLedgerAccount(depositsPaid, "1610", "Security Deposits Paid", null, isControlAccount: false, allowDirectPosting: true);

        var prepaidExp = organization.AddChildAccountGroup(assets, "1700", "Prepaid Expenses", null);
        organization.AddLedgerAccount(prepaidExp, "1710", "Prepaid Expenses", null, isControlAccount: false, allowDirectPosting: true);

        var fixedAssets = organization.AddChildAccountGroup(assets, "1800", "Fixed Assets", null);
        organization.AddLedgerAccount(fixedAssets, "1810", "Building", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(fixedAssets, "1820", "Furniture & Fixtures", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(fixedAssets, "1830", "Computers & IT Equipment", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(fixedAssets, "1840", "Vehicles", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(fixedAssets, "1850", "Laboratory Equipment", null, isControlAccount: false, allowDirectPosting: true);

        var accDep = organization.AddChildAccountGroup(assets, "1900", "Accumulated Depreciation", null);
        organization.AddLedgerAccount(accDep, "1910", "Accumulated Depreciation — Building", null, isControlAccount: false, allowDirectPosting: true, AccountNature.Contra);
        organization.AddLedgerAccount(accDep, "1920", "Accumulated Depreciation — Furniture & Fixtures", null, isControlAccount: false, allowDirectPosting: true, AccountNature.Contra);
        organization.AddLedgerAccount(accDep, "1930", "Accumulated Depreciation — Computers & IT Equipment", null, isControlAccount: false, allowDirectPosting: true, AccountNature.Contra);
        organization.AddLedgerAccount(accDep, "1940", "Accumulated Depreciation — Vehicles", null, isControlAccount: false, allowDirectPosting: true, AccountNature.Contra);
        organization.AddLedgerAccount(accDep, "1950", "Accumulated Depreciation — Laboratory Equipment", null, isControlAccount: false, allowDirectPosting: true, AccountNature.Contra);

        // LIABILITIES
        var liabilities = organization.AddRootAccountGroup("2000", "Liabilities", "Liabilities", AccountType.Liability);
        
        var vendorPay = organization.AddChildAccountGroup(liabilities, "2100", "Vendor Payables", null);
        organization.AddLedgerAccount(vendorPay, "2110", "Vendor Payables", null, isControlAccount: true, allowDirectPosting: false);

        var payrollPay = organization.AddChildAccountGroup(liabilities, "2200", "Employee & Payroll Payables", null);
        organization.AddLedgerAccount(payrollPay, "2210", "Salary Payable", null, isControlAccount: true, allowDirectPosting: false);

        var statutoryPay = organization.AddChildAccountGroup(liabilities, "2300", "Statutory Payables", null);
        organization.AddLedgerAccount(statutoryPay, "2310", "TDS Payable", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(statutoryPay, "2320", "GST Payable", null, isControlAccount: false, allowDirectPosting: true);

        var studentRefund = organization.AddChildAccountGroup(liabilities, "2400", "Student Refund Payables", null);
        organization.AddLedgerAccount(studentRefund, "2410", "Student Refund Payable", null, isControlAccount: true, allowDirectPosting: false);

        var studentSecDep = organization.AddChildAccountGroup(liabilities, "2500", "Student Security Deposits", null);
        organization.AddLedgerAccount(studentSecDep, "2510", "Student Security Deposit Liability", null, isControlAccount: true, allowDirectPosting: false);

        var loans = organization.AddChildAccountGroup(liabilities, "2600", "Loans", null);
        
        var otherCurrLiab = organization.AddChildAccountGroup(liabilities, "2700", "Other Current Liabilities", null);
        organization.AddLedgerAccount(otherCurrLiab, "2710", "Other Current Liabilities", null, isControlAccount: false, allowDirectPosting: true);

        // EQUITY / FUNDS
        var equity = organization.AddRootAccountGroup("3000", "Equity / Funds", "Equity / Funds", AccountType.Equity);
        organization.AddLedgerAccount(equity, "3100", "General Fund", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(equity, "3200", "Accumulated Surplus / Deficit", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(equity, "3300", "Current Year Surplus / Deficit", null, isControlAccount: false, allowDirectPosting: true);

        // INCOME
        var income = organization.AddRootAccountGroup("4000", "Income", "Income", AccountType.Income);

        var studentFeeInc = organization.AddChildAccountGroup(income, "4100", "Student Fee Income", null);
        organization.AddLedgerAccount(studentFeeInc, "4110", "Tuition Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4120", "Admission Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4130", "Registration Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4140", "Annual Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4150", "Examination Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4160", "Computer Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4170", "Transport Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4180", "Late Fee / Fine Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(studentFeeInc, "4190", "Other Student Fee Income", null, isControlAccount: false, allowDirectPosting: true);

        var otherOpInc = organization.AddChildAccountGroup(income, "4200", "Other Operating Income", null);
        organization.AddLedgerAccount(otherOpInc, "4210", "TC Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(otherOpInc, "4220", "ID Card Fee Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(otherOpInc, "4290", "Miscellaneous Operating Income", null, isControlAccount: false, allowDirectPosting: true);

        var donations = organization.AddChildAccountGroup(income, "4300", "Donations & Grants", null);
        organization.AddLedgerAccount(donations, "4310", "Donations", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(donations, "4320", "Grants", null, isControlAccount: false, allowDirectPosting: true);

        var financeInc = organization.AddChildAccountGroup(income, "4400", "Finance & Other Income", null);
        organization.AddLedgerAccount(financeInc, "4410", "Interest Income", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(financeInc, "4490", "Other Income", null, isControlAccount: false, allowDirectPosting: true);

        // EXPENSES
        var expenses = organization.AddRootAccountGroup("5000", "Expenses", "Expenses", AccountType.Expense);

        var empCosts = organization.AddChildAccountGroup(expenses, "5100", "Employee Costs", null);
        organization.AddLedgerAccount(empCosts, "5110", "Salary Expense", null, isControlAccount: false, allowDirectPosting: true);

        var utilities = organization.AddChildAccountGroup(expenses, "5200", "Utilities", null);
        organization.AddLedgerAccount(utilities, "5210", "Electricity Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(utilities, "5220", "Internet & Telephone Expense", null, isControlAccount: false, allowDirectPosting: true);

        var occupancy = organization.AddChildAccountGroup(expenses, "5300", "Occupancy Expenses", null);
        organization.AddLedgerAccount(occupancy, "5310", "Rent Expense", null, isControlAccount: false, allowDirectPosting: true);

        var repairs = organization.AddChildAccountGroup(expenses, "5400", "Repairs & Maintenance", null);
        organization.AddLedgerAccount(repairs, "5410", "Repairs & Maintenance Expense", null, isControlAccount: false, allowDirectPosting: true);

        var adminExp = organization.AddChildAccountGroup(expenses, "5500", "Administrative Expenses", null);
        organization.AddLedgerAccount(adminExp, "5510", "Printing & Stationery Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(adminExp, "5520", "Audit Fee Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(adminExp, "5530", "Legal & Professional Fee Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(adminExp, "5540", "Software Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(adminExp, "5550", "Advertisement Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(adminExp, "5560", "Bank Charges", null, isControlAccount: false, allowDirectPosting: true);

        var acadExp = organization.AddChildAccountGroup(expenses, "5600", "Academic Expenses", null);
        organization.AddLedgerAccount(acadExp, "5610", "Examination Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(acadExp, "5620", "Laboratory Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(acadExp, "5630", "Annual Function Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(acadExp, "5640", "Sports Expense", null, isControlAccount: false, allowDirectPosting: true);

        var opsExp = organization.AddChildAccountGroup(expenses, "5700", "Operations & Support Expenses", null);
        organization.AddLedgerAccount(opsExp, "5710", "Transport Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(opsExp, "5720", "Security Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(opsExp, "5730", "Housekeeping / Conservancy Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(opsExp, "5740", "Travel Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(opsExp, "5750", "Refreshment Expense", null, isControlAccount: false, allowDirectPosting: true);
        organization.AddLedgerAccount(opsExp, "5760", "Medical Expense", null, isControlAccount: false, allowDirectPosting: true);

        var depExp = organization.AddChildAccountGroup(expenses, "5800", "Depreciation", null);
        organization.AddLedgerAccount(depExp, "5810", "Depreciation Expense", null, isControlAccount: false, allowDirectPosting: true);

        var otherExp = organization.AddChildAccountGroup(expenses, "5900", "Other Expenses", null);
        organization.AddLedgerAccount(otherExp, "5910", "Miscellaneous Expense", null, isControlAccount: false, allowDirectPosting: true);
    }
}
