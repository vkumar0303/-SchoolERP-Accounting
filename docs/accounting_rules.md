# Accounting Rules

This document defines the strict accounting boundaries and invariants for the ERP Accounting Module.

## 1. Double-Entry Invariants
- The system MUST use double-entry bookkeeping on an **Accrual Basis**.
- For every `JournalEntry`, the `SUM(DebitAmount)` MUST exactly equal `SUM(CreditAmount)`.
- A `JournalEntryLine` cannot contain both a debit and a credit.
- A `JournalEntryLine` must contain a non-zero debit OR credit.
- A transaction that does not balance must never be posted.

## 2. Normal Balances
Determines how accounts increase/decrease:
- **ASSET**: DEBIT (Dr increases, Cr decreases)
- **LIABILITY**: CREDIT (Cr increases, Dr decreases)
- **EQUITY**: CREDIT (Cr increases, Dr decreases)
- **INCOME**: CREDIT (Cr increases, Dr decreases)
- **EXPENSE**: DEBIT (Dr increases, Cr decreases)

## 3. Accrual Accounting, Receivables & Concessions
- Receivables are strictly generated from a finalized **Fee Demand** (e.g., `Dr Academic Fee Receivable`, `Cr Tuition Fee Income`), not blindly from `FeeSetup`.
- Concessions/Waivers have a separate accounting treatment (e.g., `Dr Fee Concession`, `Cr Academic Fee Receivable`). They must be configurable as contra-income or expense based on school policy.

## 4. Voucher Lifecycle
- **DRAFT**: Incomplete, editable, no accounting impact.
- **SUBMITTED**: Ready for review, no accounting impact.
- **APPROVED**: Authorized by management, locked for editing, no accounting impact.
- **POSTED**: Accounting impact generated. Exactly **One JournalEntry** is generated per Voucher. Immutable.
- **REVERSED**: A posted voucher that has been negated by a Reversal Voucher.
- **CANCELLED**: A pre-posting voucher that is voided.
Transitions are strictly linear: `DRAFT -> SUBMITTED -> APPROVED -> POSTED`.

## 5. Posting Architecture
- **Deterministic Engine**: The Posting Engine is the sole creator of `JournalEntry` records.
- UI code is strictly forbidden from directly inserting `JournalEntryLine` records.
- **Flow**: Business Event → Voucher → Validation → Approval → Posting → JournalEntry → General Ledger.
- **Clearing Accounts**: Online payments map to clearing accounts upon transaction, and are moved to Bank accounts upon settlement reconciliation.

## 6. Period Locking
- **OPEN**: Accepts standard postings.
- **LOCKED**: Closed to standard operational users. Only high-privilege users can post adjustment entries.
- **CLOSED**: Strictly immutable. No postings of any kind permitted. Must reopen period to adjust (if policy allows).

## 7. Reversal Rules
- Posted vouchers **must not be silently edited or deleted**.
- To correct an error, a **Reversal Voucher** is created via the Reversal Engine.
- Original Journal → Reversal Journal (generates inverse debits and credits).
- The Reversal Engine explicitly bypasses `IsActive` and `AllowDirectPosting` checks to allow exact historical ledger mapping, provided the historical ledger was used in the original journal.
- Reversal chains (reversing a reversal) are strictly prohibited.
- The audit trail must preserve both the original error and the reversal, cross-linked via reversal properties.

## 8. Historical Migration & Opening Balances
- Must use an explicit `OPENING BALANCE` voucher type for cut-over data.
- **Hybrid Migration Strategy**:
  - Legacy operational history remains read-only.
  - Selected historical periods can be fully reconstructed for validation/testing.
  - Production cut-over utilizes verified Opening Balances.
- Unresolved migration differences must enter a **Migration Exceptions** process, not plugged into a "Miscellaneous Adjustment" account.

## 9. Source Traceability
- Every accounting transaction generated from legacy operational data must retain traceability (`SourceSystem`, `SourceTable`, `SourceRecordKey`, `LegacyIdentifier`, `ImportBatchId`, `MappingRuleId`).
- This allows a developer or auditor to trace any report value from statement → ledger → journal/voucher → ERP source.

## 10. Financial Reporting Architecture
- Reports (Day Book, General Ledger, Trial Balance, P&L, Balance Sheet, Cash Flow) must derive **exclusively from posted JournalEntryLines**.
- Ad-hoc queries against legacy operational tables (e.g., `Receipt`, `Payments`) must NOT be used for financial statements.
