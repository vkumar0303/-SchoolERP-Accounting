# Goal: Implement Accounting Reversal Engine (Task 2.7)

This task introduces the domain logic for reversing posted accounting transactions safely and immutably.
Posted records are never edited or deleted. Instead, an exact opposite transaction is created to neutralize the accounting effect.

## User Review Required
Please review the proposed domain modifications and the implementation strategy for the `AccountingReversalService`.

## Open Questions
- Is there any specific prefix/suffix preference for the reversal voucher's narration (e.g. `Reversal: ` vs `Reversal of `)? The plan currently defaults to `"Reversal of [OriginalVoucherNumber]: [Reason]"`.

## Proposed Changes

### SchoolERP.Domain

#### [MODIFY] [Voucher.cs](file:///c:/work%20folder/account/src/SchoolERP.Domain/Accounting/Voucher.cs)
- Add nullable properties: `ReversalOfVoucherId`, `ReversedByVoucherId` (private setters).
- Add `ReversalReason` property (private setter).
- Expand constructor to conditionally accept `reversalOfVoucherId`.
- Add an internal `MarkReversed(Guid reversedByVoucherId, string reversedBy, DateTimeOffset reversedAt, string reason)` method that safely transitions the status to `Reversed`.

#### [MODIFY] [JournalEntry.cs](file:///c:/work%20folder/account/src/SchoolERP.Domain/Accounting/JournalEntry.cs)
- Add nullable properties: `ReversalOfJournalEntryId`, `ReversedByJournalEntryId` (private setters).
- Add `CreateReversal(Voucher reversalVoucher, JournalEntry originalJournal, string description)` static factory method.
- Add an internal `MarkReversed(Guid reversedByJournalEntryId, string reversedBy, DateTimeOffset reversedAt)` method to transition the status to `Reversed`.

#### [NEW] [AccountingReversalService.cs](file:///c:/work%20folder/account/src/SchoolERP.Domain/Accounting/AccountingReversalService.cs)
- A pure domain service responsible for validating reversal constraints and generating reversal records.
- **Method Signature:** 
  ```csharp
  public (Voucher ReversalVoucher, JournalEntry ReversalJournal) Reverse(
      Voucher originalVoucher,
      JournalEntry originalJournal,
      FinancialYear targetFinancialYear,
      AccountingPeriod targetAccountingPeriod,
      IEnumerable<LedgerAccount> ledgerAccounts,
      string reversalVoucherNumber,
      DateOnly reversalDate,
      string userId,
      string reason)
  ```
- **Validation logic:**
  - Verify Original Voucher/Journal are `Posted`.
  - Check against duplicate reversals (`Status == Reversed` or `ReversedByVoucherId != null`).
  - Prevent reversing a reversal (`ReversalOfVoucherId != null`).
  - Original Journal matches Original Voucher.
  - User and Reason are non-empty.
  - Reversal Number is non-empty.
  - Target `FinancialYear` and `AccountingPeriod` are open, belong to same Organization, and contain `reversalDate`.
  - All original `LedgerAccount`s are supplied (inactive allowed, missing/duplicates rejected).
- **Generation logic:**
  - Create the `ReversalVoucher` in `Draft`, transition through `Submitted`, `Approved`.
  - Create the `ReversalJournal` based on original lines, swapping Debit/Credit. Transition through `Finalized`.
  - Mark `ReversalVoucher` and `ReversalJournal` as `Posted` using the same `DateTimeOffset.UtcNow`.
  - Mark Original Voucher and Journal as `Reversed` securely.

### SchoolERP.Domain.Tests

#### [NEW] [AccountingReversalServiceTests.cs](file:///c:/work%20folder/account/tests/SchoolERP.Domain.Tests/AccountingReversalServiceTests.cs)
- Write tests for:
  - Basic Successful Reversal
  - Opposite Lines & Exact Reversal Amounts verification
  - Multi-Line Reversal verification
  - Relationship Fields and Audit Metadata checks
  - Original Immutability check
  - Locked Original Period (success expected)
  - Locked Target Period, Closed Target Year (failures expected)
  - Different Financial Year (success expected if open)
  - Cross Organization Target (failure expected)
  - Inactive Ledger (success expected), Missing Ledger, Duplicate Ledgers (failures expected)
  - Invalid Original Status (failure expected)
  - Double Reversal / Reversing Reversal (failures expected)
  - Blank User/Reason/Number checks (failures expected)
  - Failed Reversal Atomicity
  - Net Accounting Effect calculations

#### [MODIFY] [VoucherTests.cs](file:///c:/work%20folder/account/tests/SchoolERP.Domain.Tests/VoucherTests.cs)
- Test `MarkReversed` state changes and immutability.

#### [MODIFY] [JournalEntryTests.cs](file:///c:/work%20folder/account/tests/SchoolERP.Domain.Tests/JournalEntryTests.cs)
- Test `MarkReversed` state changes and immutability.

## Verification Plan

### Automated Tests
- Run `dotnet build` to ensure project compiles without errors.
- Run `dotnet test` to execute all unit tests, requiring 0 failures.

### Manual Verification
- None required for this phase as it is purely domain logic. All verification will be encapsulated in automated testing.
