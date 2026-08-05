# Legacy Accounting Mapping Proposal

This document outlines the proposed mapping of legacy ERP events to double-entry accounting events. 
All mappings have an approval status of **PROPOSED**.

## 1. Fee Mapping Examples (Accrual Basis)

| Legacy Source | Legacy Value | Proposed Accounting Event | Proposed Debit Account | Proposed Credit Account | Confidence | Reasoning | Approval Status |
|---|---|---|---|---|---|---|---|
| Fee Demand | Tuition Fee | Fee Accrual (Demand generation) | Academic Fee Receivable | Tuition Fee Income | HIGH | Accrual architecture | PROPOSED |
| Receipt | Tuition Fee | Fee Collection (Payment) | Bank/Cash/Clearing | Academic Fee Receivable | HIGH | Settles receivable | PROPOSED |
| Fee Demand | Transport | Fee Accrual (Demand generation) | Transport Fee Receivable | Transport Fee Income | HIGH | Separate control acc | PROPOSED |
| Receipt | Transport | Fee Collection (Payment) | Bank/Cash/Clearing | Transport Fee Receivable | HIGH | Settles receivable | PROPOSED |
| Concession | Tuition Fee | Concession Applied | Fee Concession (Contra/Exp) | Academic Fee Receivable | HIGH | Transparent discounts | PROPOSED |
| Fee Demand | FINE | Fee Accrual (Demand generation) | Other Student Receivable | Late Fee / Fine Income | HIGH | Direct mapping | PROPOSED |
| Receipt | FINE | Fee Collection (Payment) | Bank/Cash/Clearing | Other Student Receivable | HIGH | Settles receivable | PROPOSED |

## 2. Expense Mapping Examples

| Legacy Source | Legacy Value | Proposed Accounting Event | Proposed Debit Account | Proposed Credit Account | Confidence | Reasoning | Approval Status |
|---|---|---|---|---|---|---|---|
| Pay_Head | SALARY | Salary Payment | Salary Expense | Bank/Cash | HIGH | Standard expense | PROPOSED |
| Pay_Head | ELECTRIC / ELECTRIC BILL / ELECTICAL | Utility Payment | Electricity Expense | Bank/Cash | HIGH | Normalization required | PROPOSED |
| Pay_Head | AUDIT EXP / AUDIT EXP AC | Professional Fees | Audit Fee | Bank/Cash | HIGH | Normalization required | PROPOSED |
| Pay_Head | PRINTING / STATIONARY | Office Supplies | Printing & Stationery | Bank/Cash | HIGH | Normalization required | PROPOSED |
| Pay_Head | MAINTAINENCE / SCHOOL MANTAINENCE | Facilities | Repairs & Maintenance | Bank/Cash | HIGH | Normalization required | PROPOSED |

---

## Architectural Decisions Reached

Based on business review, the following core architectural decisions have been finalized and are reflected in the design documentation:

1. **Accounting Basis**: The new system utilizes strict **Accrual Accounting**.
2. **Receivable Generation**: Receivables are generated explicitly from finalized Fee Demands, avoiding automatic creation from unvalidated `FeeSetup` rows.
3. **Concessions**: Concessions and waivers are handled as separate accounting concepts (debiting a concession account, crediting the receivable) allowing gross income and discounts to be visible.
4. **Transport Receivables**: Managed via a distinct `Transport Fee Receivable` control account.
5. **Online Payments**: Processed through intermediate Payment Gateway Clearing accounts.
6. **Security Deposits**: Refundable deposits are explicitly logged as Liability, never as Income.
7. **Inventory Purchases**: Configurable Asset Policy will determine if an item is expensed or capitalized to Fixed Assets.
8. **Historical Migration**: A **Hybrid Migration Strategy** will be used. Legacy records remain read-only; production starts via Opening Balances cut-over, while specific historical periods may be reconstructed for engine validation.
9. **Financial Year**: Defaults to April 1 – March 31, but is configurable dynamically via `FiscalYearStartMonth`.
10. **Multi-Organization**: The domain is explicitly designed to be `Organization` and `Branch` aware from day one.
