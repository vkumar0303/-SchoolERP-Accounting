# Accounting Mapping Matrix

Defines the explicit double-entry logic required for every financial business event. 

| Business Event | Voucher Type | Debit Ledger | Credit Ledger | Validation Rules | Reversal Strategy |
|---|---|---|---|---|---|
| Application Fee Collected | Receipt | Bank / Cash | Application Fee Income | Must have valid applicant profile | Reverse Receipt Voucher |
| Term Fee Generated | Journal | Student Receivable (Asset) | Tuition Fee Income | Student must be Active | Reverse Journal |
| Fee Collected | Receipt | Bank / Cash | Student Receivable (Asset) | Amount <= Outstanding Balance | Reverse Receipt Voucher |
| Fee Concession | Journal | Discount / Concession Expense | Student Receivable (Asset) | Valid Approval ID required | Reverse Journal |
| Salary Generated | Journal | Salary Expense | Salary Payable (Liability) | Employee must be Active | Reverse Journal |
| Salary Disbursed | Payment | Salary Payable (Liability) | Bank | Amount <= Payable | Reverse Payment Voucher |
| Goods Receipt (GRN) | Journal | Inventory Asset | GRN Clearing (Liability) | Valid PO required | Reverse Journal |
| Vendor Invoice Logged | Journal | GRN Clearing (Liability) | Accounts Payable (Vendor) | Match against GRN quantities | Reverse Journal |
| Vendor Payment | Payment | Accounts Payable (Vendor) | Bank | Valid Invoice Ref required | Reverse Payment Voucher |
| Stock Issued (Consumed) | Journal | Department Consumable Expense| Inventory Asset | Valid stock availability | Reverse Journal |
| Hostel Fee Generated | Journal | Student Receivable | Hostel Income | Valid room allotment | Reverse Journal |
| Transport Fee Generated | Journal | Student Receivable | Transport Income | Valid route assignment | Reverse Journal |
| Library Fine Imposed | Journal | Student Receivable | Library Fine Income | Overdue days > 0 | Reverse Journal |

## Mapping Rules:
1. **No Hardcoding**: Ledger Account mappings must be resolvable via configuration (e.g., "Tuition Fee Income" maps to Account ID configured in Fee Module settings).
2. **Receivable/Payable Isolation**: Student ledgers and Vendor ledgers should ideally be backed by Sub-Ledger structures if transaction volume dictates, otherwise generic Control Accounts (e.g. Total Student Receivables) are used while retaining specific identities on the Journal Entry Line.
3. **Immutability**: Reversal Strategy always points to the AccountingReversalService. Direct DB modifications are strictly prohibited.
