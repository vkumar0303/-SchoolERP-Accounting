# Chart of Accounts Proposal

This is an initial proposed Chart of Accounts appropriate for a school. 
**Note:** Do not treat these mappings as final. They are PROPOSED.

| Account Code | Account Name | Account Type | Parent Group | Normal Balance | Direct Posting Allowed | Purpose | Legacy Mapping Candidates |
|---|---|---|---|---|---|---|---|
| **1000** | **ASSETS** | **ASSET** | **Root** | **DEBIT** | **No** | | |
| 1100 | Cash & Cash Equivalents | ASSET | ASSETS | DEBIT | No | | |
| 1110 | Cash in Hand | ASSET | Cash & Cash Equivalents | DEBIT | Yes | Cash on hand | |
| 1200 | Bank Accounts | ASSET | ASSETS | DEBIT | Yes | Bank balances | |
| 1250 | Payment Clearing Accounts| ASSET | ASSETS | DEBIT | Yes | Paytm, Razorpay Clearing | |
| 1300 | Student Receivables | ASSET | ASSETS | DEBIT | No | | |
| 1310 | Academic Fee Receivable | ASSET | Student Receivables | DEBIT | Yes | Fees owed for academics| |
| 1320 | Transport Fee Receivable | ASSET | Student Receivables | DEBIT | Yes | Fees owed for transport| |
| 1330 | Hostel Fee Receivable | ASSET | Student Receivables | DEBIT | Yes | Fees owed for hostel | |
| 1390 | Other Student Receivable | ASSET | Student Receivables | DEBIT | Yes | Other student dues | |
| 1400 | Employee Advances | ASSET | ASSETS | DEBIT | Yes | Salary advances | |
| 1500 | Vendor Advances | ASSET | ASSETS | DEBIT | Yes | Advances paid to vendors | |
| 1600 | Deposits Paid | ASSET | ASSETS | DEBIT | Yes | Security deposits paid out | |
| 1700 | Prepaid Expenses | ASSET | ASSETS | DEBIT | Yes | Prepaid rent/insurance | |
| **1800** | **Fixed Assets** | **ASSET** | **ASSETS** | **DEBIT** | **No** | | |
| 1810 | Building | ASSET | Fixed Assets | DEBIT | Yes | | |
| 1820 | Furniture | ASSET | Fixed Assets | DEBIT | Yes | | |
| 1830 | Computers | ASSET | Fixed Assets | DEBIT | Yes | | |
| 1840 | Vehicles | ASSET | Fixed Assets | DEBIT | Yes | | |
| 1850 | Laboratory Equipment | ASSET | Fixed Assets | DEBIT | Yes | | |
| 1899 | Accumulated Depreciation | ASSET | Fixed Assets | CREDIT | Yes | Contra asset | |
| | | | | | | | |
| **2000** | **LIABILITIES** | **LIABILITY** | **Root** | **CREDIT** | **No** | | |
| 2100 | Vendor Payables | LIABILITY | LIABILITIES | CREDIT | Yes | Amounts owed to vendors | |
| 2200 | Salary Payable | LIABILITY | LIABILITIES | CREDIT | Yes | Accrued salary | |
| 2300 | Statutory Payables | LIABILITY | LIABILITIES | CREDIT | No | | |
| 2310 | TDS Payable | LIABILITY | Statutory Payables | CREDIT | Yes | | |
| 2320 | GST Payable | LIABILITY | Statutory Payables | CREDIT | Yes | | |
| 2400 | Student Refund Payable | LIABILITY | LIABILITIES | CREDIT | Yes | | |
| 2500 | Security Deposit Liability| LIABILITY | LIABILITIES | CREDIT | Yes | Refundable student deposits| |
| 2600 | Loans | LIABILITY | LIABILITIES | CREDIT | Yes | Bank/Director loans | |
| 2900 | Other Current Liabilities | LIABILITY | LIABILITIES | CREDIT | Yes | | |
| | | | | | | | |
| **3000** | **EQUITY / FUND** | **EQUITY** | **Root** | **CREDIT** | **No** | | |
| 3100 | Opening Balance Equity | EQUITY | EQUITY / FUND | CREDIT | Yes | Used for migrations | |
| 3200 | General Fund | EQUITY | EQUITY / FUND | CREDIT | Yes | | |
| 3300 | Accumulated Surplus | EQUITY | EQUITY / FUND | CREDIT | Yes | | |
| 3400 | Current Year Surplus | EQUITY | EQUITY / FUND | CREDIT | No | Auto-calculated P&L | |
| 3500 | Restricted Funds | EQUITY | EQUITY / FUND | CREDIT | Yes | E.g., Building Fund | |
| | | | | | | | |
| **4000** | **INCOME** | **INCOME** | **Root** | **CREDIT** | **No** | | |
| 4100 | Tuition Fee Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: Tution Fee` |
| 4110 | Admission Fee Income | INCOME | INCOME | CREDIT | Yes | | |
| 4120 | Registration Fee Income | INCOME | INCOME | CREDIT | Yes | | |
| 4130 | Annual Fee Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: Annual Fee` |
| 4140 | Examination Fee Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: Exam Fee` |
| 4150 | Computer Fee Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: Computer Fee`|
| 4160 | Transport Fee Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: Transport` |
| 4170 | Late Fee / Fine Income | INCOME | INCOME | CREDIT | Yes | | `FeeCaption: FINE` |
| 4180 | TC Fee Income | INCOME | INCOME | CREDIT | Yes | | |
| 4190 | ID Card Fee Income | INCOME | INCOME | CREDIT | Yes | | |
| 4200 | Other Student Fee Income| INCOME | INCOME | CREDIT | Yes | | |
| 4300 | Donations / Grants | INCOME | INCOME | CREDIT | Yes | | |
| 4400 | Interest Income | INCOME | INCOME | CREDIT | Yes | | |
| 4900 | Miscellaneous Income | INCOME | INCOME | CREDIT | Yes | | |
| | | | | | | | |
| **5000** | **EXPENSES** | **EXPENSE** | **Root** | **DEBIT** | **No** | | |
| 5100 | Salary Expense | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: SALARY` |
| 5200 | Electricity Expense | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: ELECTRIC`, `ELECTRIC BILL` |
| 5210 | Rent Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5220 | Repairs & Maintenance | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: MAINTAINENCE` |
| 5230 | Printing & Stationery | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: PRINTING`, `STATIONARY` |
| 5240 | Internet / Telephone | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5250 | Transport Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5300 | Audit Fee | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: AUDIT EXP` |
| 5310 | Legal / Professional Fee| EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5400 | Examination Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5410 | Annual Function Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5420 | Laboratory Expense | EXPENSE | EXPENSES | DEBIT | Yes | | `Pay_Head: SCIENCE LAB` |
| 5500 | Software Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5510 | Security Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5520 | Housekeeping | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5600 | Travel Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5610 | Refreshment Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5620 | Medical Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5700 | Advertisement Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5800 | Bank Charges | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5900 | Depreciation Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
| 5999 | Miscellaneous Expense | EXPENSE | EXPENSES | DEBIT | Yes | | |
