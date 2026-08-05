# Implement Accounting Posting Engine (Task 2.6)

This plan outlines the implementation of the `AccountingPostingService` which governs the transition of an `Approved` Voucher and `Finalized` JournalEntry into the `Posted` state.

## Proposed Changes

### 1. `SchoolERP.Domain`

#### [MODIFY] `Voucher.cs`
- Add `public string? PostedBy { get; private set; }`
- Add internal method `internal void MarkPosted(string userId, DateTimeOffset postedAt)` that throws if the status is not `Approved`, and updates `Status = VoucherStatus.Posted`, `PostedBy = userId`, and `PostedAt = postedAt`.
- Ensure methods like `Cancel`, `Submit`, `Approve`, `Reject`, `ReturnToDraft`, `UpdateNarration`, and `UpdateReferenceNumber` explicitly reject mutations when `Status == VoucherStatus.Posted`.

#### [MODIFY] `JournalEntry.cs`
- Add `public string? PostedBy { get; private set; }`
- Add internal method `internal void MarkPosted(string userId, DateTimeOffset postedAt)` that throws if the status is not `Finalized`, and updates `Status = JournalEntryStatus.Posted`, `PostedBy = userId`, and `PostedAt = postedAt`.
- Ensure structural mutations like `AddDebitLine`, `AddCreditLine`, `RemoveLine`, and `Finalize` explicitly reject mutations when `Status == JournalEntryStatus.Posted`.

#### [MODIFY] `JournalEntryLine.cs`
- Remove the EF Core-specific comment (`// Required by EF Core`) per Task 2.5 cleanup instructions. 

#### [NEW] `AccountingPostingService.cs`
Create a pure domain service with method:
`public void Post(Voucher voucher, JournalEntry journalEntry, FinancialYear financialYear, AccountingPeriod accountingPeriod, IEnumerable<LedgerAccount> ledgerAccounts, string userId, DateTimeOffset postedAt)`

**Validation Steps:**
1. **User identity**: `userId` must not be blank.
2. **Voucher state**: `voucher.Status == VoucherStatus.Approved`.
3. **Journal state**: `journalEntry.Status == JournalEntryStatus.Finalized`.
4. **Identity Match**: `journalEntry.VoucherId == voucher.Id`, and their `OrganizationId`, `FinancialYearId`, `AccountingPeriodId`, and Dates must align.
5. **FinancialYear validity**: Must equal `voucher.FinancialYearId`, belong to the same Organization, and have `Status == FinancialYearStatus.Open`.
6. **AccountingPeriod validity**: Must equal `voucher.AccountingPeriodId`, belong to the `FinancialYear`, contain the `VoucherDate`, and have `Status == AccountingPeriodStatus.Open`.
7. **Journal Balance**: Re-verify at least 2 lines, `TotalDebit > 0`, `TotalCredit > 0`, and `IsBalanced`.
8. **Ledger Integrity**:
   - `ledgerAccounts` must contain unique IDs, and must cover every `LedgerAccountId` in `journalEntry.Lines`.
   - Each mapped `LedgerAccount` must belong to the same Organization.
   - Each mapped `LedgerAccount` must have `IsActive == true`.
   - Each mapped `LedgerAccount` must have `AllowDirectPosting == true`.
9. **Mutation**: Only after all checks pass, invoke `voucher.MarkPosted(userId, postedAt)` and `journalEntry.MarkPosted(userId, postedAt)`.

### 2. `SchoolERP.Domain.Tests`

#### [NEW] `AccountingPostingServiceTests.cs`
Add a comprehensive suite of domain tests to verify all posting-time validations:
- Successful posting updates `Status`, `PostedAt`, `PostedBy` on both aggregates.
- Rejects non-Approved vouchers (e.g. Draft, Submitted).
- Rejects non-Finalized journals (e.g. Draft).
- Prevents double-posting (attempting to post an already posted voucher/journal).
- Rejects voucher/journal mismatch.
- Rejects closed/closing FinancialYear.
- Rejects locked/closed AccountingPeriod.
- Rejects missing ledger account coverage.
- Rejects deactivated ledger account (`IsActive == false`).
- Rejects non-direct posting account (`AllowDirectPosting == false`).
- Rejects duplicate ledger items in the supplied list.
- Rejects mismatching Organization in ledger.
- Validates decimal integrity.
- Atomic failure: Verifies state is unmodified if posting fails mid-validation.

#### [MODIFY] `VoucherTests.cs` & `JournalEntryTests.cs`
- Add tests to confirm Immutability after posting (e.g., cannot Cancel a posted voucher, cannot add a line to a posted journal).

### 3. Documentation

#### [MODIFY] `accounting_rules.md` & `accounting_domain_model.md`
- Detail the Posting Engine's role and rules (Voucher + Journal final validation).
- Clarify that Posting means the transaction has entered the books and is immutable (cannot be cancelled, requires reversal).
- Note that reversals are NOT yet implemented.
- Note that Ledger balance mutation is handled separately (Reporting/Read models).

## User Review Required
Please review the domain validations listed for `AccountingPostingService` above. Let me know if everything accurately reflects your vision for Task 2.6 before I proceed with the implementation!
