# Accounting Domain Model

This document outlines the core domain entities for the new School ERP Accounting Module.

## Domain Model Diagram

```mermaid
erDiagram
    Organization ||--o{ Branch : "has"
    Organization ||--o{ FinancialYear : "has"
    FinancialYear ||--o{ AccountingPeriod : "divided into"
    AccountGroup ||--o{ LedgerAccount : "contains"
    AccountGroup ||--o{ AccountGroup : "parent of"
    
    Voucher ||--|| JournalEntry : "generates"
    JournalEntry ||--o{ JournalEntryLine : "contains"
    
    LedgerAccount ||--o{ JournalEntryLine : "balances in"
    CostCenter ||--o{ JournalEntryLine : "allocates to"
    
    SourceReference ||--|| JournalEntry : "traces to"
    ImportBatch ||--o{ SourceReference : "processes"
    ImportBatch ||--o{ MigrationException : "generates"
    
    AccountingMappingRule ||--o{ AccountingMappingRuleLine : "contains"
    AccountingMappingRuleLine }o--|| LedgerAccount : "maps to"
```

## Core Entities

### Organization
Represents the school/legal accounting entity.
- `OrganizationId`
- `Name`
- `LegalName`
- `PAN`
- `GSTIN`
- `Address`
- `BaseCurrency`
- `FiscalYearStartMonth` (Default: 4 for April)

### Branch
Optional dimension for multi-branch/school deployments.
- `BranchId`
- `OrganizationId`
- `Name`
- `Code`

### FinancialYear
- `FinancialYearId`
- `OrganizationId`
- `Name` (e.g., "2024-25")
- `StartDate`
- `EndDate`
- `Status` (OPEN, CLOSING, CLOSED)

### AccountingPeriod
Monthly/period-level control within a FinancialYear.
- `AccountingPeriodId`
- `FinancialYearId`
- `Name` (e.g., "April 2025")
- `StartDate`
- `EndDate`
- `Status` (OPEN, LOCKED, CLOSED)
*Purpose*: Useful for monthly reconciliation, preventing backdated postings into closed months without opening the entire year.

### AccountGroup & LedgerAccount
Chart of Accounts hierarchy.
- `AccountGroup`: `AccountGroupId`, `ParentGroupId`, `Name`, `AccountType` (ASSET, LIABILITY, EQUITY, INCOME, EXPENSE)
- `LedgerAccount`: `LedgerAccountId`, `AccountCode`, `Name`, `Description`, `AccountGroupId`, `AccountType`, `NormalBalance`, `IsControlAccount`, `AllowDirectPosting`, `IsActive`, `CreatedAt`, `UpdatedAt`

### CostCenter
- `CostCenterId`, `Code`, `Name`, `IsActive`
*Examples*: Administration, Primary Section, Transport, Hostel, Laboratory.

### PartyReference
- `PartyReferenceId`, `PartyType` (STUDENT, VENDOR, EMPLOYEE, OTHER), `OperationalIdentifier` (e.g., ERP Student ID)
*Purpose*: Links accounting transactions to operational identities without duplicating them.

### Voucher
The business transaction document.
- `VoucherId`, `VoucherNumber`, `VoucherType` (RECEIPT, PAYMENT, CONTRA, JOURNAL, PURCHASE, INCOME, DEBIT NOTE, CREDIT NOTE, OPENING BALANCE)
- `VoucherDate`, `FinancialYearId`, `AccountingPeriodId`, `BranchId`
- `Narration`, `ReferenceNumber`
- `Status` (DRAFT, SUBMITTED, APPROVED, POSTED, REVERSED, CANCELLED, REJECTED)
- `CreatedBy`, `CreatedAt`, `SubmittedBy`, `SubmittedAt`, `ApprovedBy`, `ApprovedAt`, `RejectedBy`, `RejectedAt`, `RejectionReason`, `CancelledBy`, `CancelledAt`, `CancellationReason`, `PostedAt`, `ReversedAt`, `ReversedBy`, `ReversalOfVoucherId`, `ReversedByVoucherId`, `ReversalReason`

*Lifecycle*:
- **Draft** → **Submitted** → **Approved**
- **Submitted** → **Rejected** → **Draft**
- **Unposted Cancellation**: Unposted vouchers (Draft, Submitted, Approved, Rejected) can be transitioned to **Cancelled**.
- **Posted/Reversed**: Posted transactions cannot be cancelled and require future **Reversal**. Reversals generate a new Voucher of type Journal containing opposite accounting entries and linked via `ReversalOfVoucherId` and `ReversedByVoucherId`. Reversal chains are not permitted.

### JournalEntry & JournalEntryLine
The accounting effect of an Approved Voucher. One Voucher generates exactly One JournalEntry.
- `JournalEntry`: `JournalEntryId`, `OrganizationId`, `VoucherId`, `FinancialYearId`, `AccountingPeriodId`, `JournalDate`, `Status` (DRAFT, FINALIZED, POSTED, REVERSED), `Description`, `FinalizedAt`, `PostedAt`, `ReversedAt`, `ReversedBy`, `ReversalOfJournalEntryId`, `ReversedByJournalEntryId`.
- `JournalEntryLine`: `JournalEntryLineId`, `JournalEntryId`, `LedgerAccountId`, `Description`, `DebitAmount`, `CreditAmount`

*Lifecycle*:
- **Draft** → **Finalized**
- Requires at least two lines, `TotalDebit == TotalCredit`, positive values.
- Ledger lines must reference active accounts inside the organization that permit direct posting. Reversal lines bypass IsActive/AllowDirectPosting checks to allow true reversal of historical accounts.
- NormalBalance does not prohibit debit/credit.
- Finalized is NOT Posted. Posting is executed via `AccountingPostingService` which marks it POSTED. Reversals mark it REVERSED.

### Source Traceability
- `SourceReference`: `SourceSystem` (e.g., LegacySchoolERP), `SourceTable`, `SourceRecordKey`, `LegacyIdentifier`, `ImportBatchId`, `MappingRuleId`, `SourceTransactionDate`
*Purpose*: Enables tracing any ledger line back to the exact ERP operational record.

### AccountingMappingRule & AccountingMappingRuleLine
Configurable rules to map operational events to accounting entries supporting complex multi-line journals.
- `AccountingMappingRule`: `RuleId`, `SourceEvent`, `Conditions`
- `AccountingMappingRuleLine`: `RuleLineId`, `RuleId`, `LineType` (DEBIT/CREDIT), `LedgerAccountId`, `CalculationExpression`

### MigrationException
- `ExceptionId`, `ImportBatchId`, `SourceReference`, `ExceptionType`, `ExpectedAmount`, `ActualAmount`, `Difference`, `Status`, `Resolution`, `ResolvedBy`, `ResolvedAt`
*Purpose*: Handles validation failures during migration without silently adjusting balances.

### AuditLog
- Tracks user, timestamp, action, and changes across all financial configuration and posting operations.
