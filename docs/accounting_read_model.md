# Accounting Read Model Architecture

## Objective
The School ERP Accounting Module utilizes an asynchronous Read Model strategy for generating reports. The first implemented model is the General Ledger / Ledger Statement, providing atomic and high-performance financial reporting.

## Principles

1. **Source of Truth**
   The sole source of truth for financial movements is the **JournalEntry** and its associated **JournalEntryLine**s. Vouchers dictate the workflow, but the Journal dictates the accounting.

2. **Eligible Movements**
   To be economically effective in reports, a JournalEntry must have a status of:
   * `Posted`
   * `Reversed`
   
   Draft and Finalized journals are excluded. Reversed journals are explicitly included alongside their reversal counterparts (which are in `Posted` status), ensuring a transparent audit trail with a net zero economic effect.

3. **No Cached Balances**
   Current balances are derived strictly through dynamic SQL aggregations of JournalEntry lines. Stored balances are prone to anomalies and concurrency hazards. By executing a sum of `DebitAmount - CreditAmount` on economically effective lines, we ensure an accurate result. Balances are dynamically derived from authoritative persisted journal entries at query time.

4. **No N+1 Queries**
   EF Core Projections (`.Select(...)`) are employed to read precisely the required data over SQL joins, avoiding entity tracking overhead and row multiplication (a risk introduced by Compound Journals). 

## Branch Isolation
When reporting is filtered by a `BranchId`, the isolation propagates to **both** the Opening Balance calculation and the Period Movement query. The read model validates that the provided Branch belongs to the queried Organization. Unfiltered queries (BranchId = null) automatically consolidate across the entire Organization.

## Balance Calculation
Instead of forcing callers to deal with signed decimals directly or manage "Normal Balance" logic (which can create misleading outcomes in overdraft scenarios), the backend converts all balances using a strict uniform logic:
* Positive value = `Debit`
* Negative value = `Credit`
* Zero = `Zero`

The `AccountingBalanceDto` conveys this unambiguous state to UI/consumers.

## Concurrency
By removing updates to cached balance columns during transaction processing, the transaction layer enjoys higher write concurrency without row contention on `LedgerAccount`. 

## Deterministic Ordering
Movements are strictly sorted by:
1. `AccountingDate`
2. `VoucherNumber`
3. `JournalEntryId`
4. `JournalEntryLineId`

This guarantees stable running balance generation even when multiple journals are posted on the identical calendar date.

## Security
Queries are tightly bound to the `OrganizationId`. Infrastructure-level constraints explicitly forbid retrieving data belonging to other organizations or querying outside the bounds of the specified `FinancialYear`.
