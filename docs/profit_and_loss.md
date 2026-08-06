# Profit & Loss Statement (P&L) Read Model

## Purpose
The Profit & Loss read model answers the core accounting questions for a given time period:
1. What income was recognized?
2. What expenses were recognized?
3. What is Total Income?
4. What is Total Expense?
5. What is the Net Profit/Surplus or Net Loss/Deficit?

## Source of Truth
The P&L derives strictly from economically effective accounting journals:
- `JournalEntryStatus.Posted`
- `JournalEntryStatus.Reversed`

It does NOT rely on Voucher amounts, stored LedgerAccount balances, legacy receipts, legacy payments, or manually maintained report totals.

## Period Movement Semantics
Unlike the General Ledger or Trial Balance, the P&L evaluates activity **strictly** during the requested date range (`FromDate <= AccountingDate <= ToDate`).
Opening balances (activity before `FromDate`) do not influence the current period's Income or Expense figures.

## Income / Expense Scope
The P&L includes only `Income` and `Expense` ledger accounts. It explicitly excludes `Asset`, `Liability`, and `Equity` accounts.

## Sign Convention & Contributions
Following our core signed convention:
- **Debit** = positive signed math
- **Credit** = negative signed math

However, for reporting purposes, Income and Expense are evaluated as contributions:
- **Income Contribution** = `PeriodCredits - PeriodDebits` (Income normally accumulates on the Credit side).
- **Expense Contribution** = `PeriodDebits - PeriodCredits` (Expense normally accumulates on the Debit side).

## Abnormal Balances
Abnormal balances are when an account accumulates movement opposite to its natural type (e.g., an Income account with more Debits than Credits, representing net refunds).

**Important**: We do NOT apply `Math.Abs` to force abnormal movements into positive numbers. Negative contributions mathematically reduce the overall Income or Expense total, accurately reflecting economic reality. The read model preserves the explicit `Side` (Debit/Credit) and provides an `IsAbnormalBalance` flag to allow presentation layers to highlight anomalous ledgers without compromising mathematical integrity.

## AccountGroup Hierarchy
The P&L is naturally hierarchical. The read model pulls all `AccountGroups` (Income/Expense) and builds a full recursive tree in-memory based on `ParentGroupId`. 

**No Double-Counting**: A ledger account belongs to exactly one `AccountGroup`. The `GroupTotal` is exactly the sum of its direct ledgers plus the `GroupTotal` of all its immediate children.

## Reversals
If an original transaction and its reversal both occur inside the period, the net effect on P&L is 0.
If the original is before the period and the reversal is inside, only the reversal affects the current P&L.
If the original is inside the period and the reversal is future (after `ToDate`), the original stands and the reversal is ignored for the current report.

## Zero Activity & Inactive Ledgers
Accounts with zero activity (`PeriodDebits == 0 && PeriodCredits == 0`) are excluded by default, unless `IncludeZeroActivityAccounts` is requested.
A ledger account with net-zero activity (`PeriodDebits == 1000 && PeriodCredits == 1000`) is explicitly considered as having activity and remains visible.
Historical (inactive) ledgers are never filtered out if they had valid activity during the requested period.

## Branch and FY Scope
The query requires an explicit `FinancialYearId`. P&L bounds are strict: `FromDate >= FY.StartDate` and `ToDate <= FY.EndDate`. Cross-FY reporting is unsupported in v1. 
An optional `BranchId` fully isolates the P&L to transactions explicitly assigned to that Branch (via the Voucher).

## Net Result Terminology
The core business logic yields an explicit `ProfitAndLossResultType`:
- `Profit`
- `Loss`
- `BreakEven`

We preserve absolute values only at the final `NetAmount` level because the `ResultType` accurately preserves the economic direction.
Note: While the architectural enum uses `Profit/Loss`, presentation layers for schools and non-profits may choose to display these as `Surplus/Deficit`.

## Trial Balance Consistency
The P&L underlying debit/credit aggregates for any Income/Expense account must exactly reconcile with a Trial Balance generated for identical parameters. Integration tests enforce this invariant continuously.

## No Stored Balances or Comparative Reporting
To guarantee perfect mathematical accuracy, this architecture explicitly avoids storing P&L balances or creating report tables. All reporting is generated directly from `JournalEntryLines`. Comparative reporting (Prior Year, Budgets) is deferred to future architectural revisions.
