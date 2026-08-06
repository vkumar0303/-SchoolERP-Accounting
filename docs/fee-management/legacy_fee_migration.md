# Legacy Fee Migration Strategy

This strategy dictates how legacy fee records (previously profiled) map into the new strictly balanced Domain.

## Legacy Tables Profiled
* `tbl_FeeDemands` (Legacy Invoices)
* `tbl_FeeReceipts` (Legacy Collections)
* `tbl_FeeConcessions` (Legacy Discounts)

## Transformation Rules

### 1. `tbl_FeeDemands`
* **Condition**: If demand was generated in a historical financial year.
* **Transformation**: Convert to new `FeeDemand`. Generate corresponding historical `JournalEntry` (Debit Receivable, Credit Income).
* **Validation**: Legacy demand amount must > 0.

### 2. `tbl_FeeReceipts`
* **Transformation**: Convert to `FeeReceipt`. Generate historical `ReceiptVoucher` (Debit Cash/Bank, Credit Receivable).
* **Validation**: Must have valid mapping to a `tbl_FeeDemands` ID. If legacy receipt was "Unallocated" advance, map directly to Student Advance Liability account.

### 3. `tbl_FeeConcessions`
* **Transformation**: Convert to `Concession`. Generate historical `JournalEntry` (Debit Discount Expense, Credit Receivable).

## Migration Order
1. Migrate Academic Sessions and Fee Structures.
2. Migrate Students and create Accounting Sub-Ledgers.
3. Migrate `tbl_FeeDemands` chronologically.
4. Migrate `tbl_FeeConcessions`.
5. Migrate `tbl_FeeReceipts`.

## Exception Handling
If a legacy receipt references a deleted/orphaned student, the script will map the `FeeReceipt` to a `Suspense - Orphan Receipts` ledger. The migration script will NEVER drop a receipt entirely, to ensure the historical bank balance remains accurate.
