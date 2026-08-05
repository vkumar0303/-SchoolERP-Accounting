# Phase 0 & 1: Project Discovery and Foundation

I have completed the initial discovery steps outlined in the `School_ERP_Accounting_Module_Project_Blueprint.docx`. 
This includes restoring the legacy ERP database, generating a Data Dictionary, mapping financial source tables, and creating the target .NET Modular Monolith solution.

## User Review Required

> [!IMPORTANT]
> Please review the Financial Data Source mapping and the proposed next steps before we proceed to build the actual Accounting Domain logic. The blueprint strictly prohibits guessing mappings without understanding the data.

## Open Questions

> [!WARNING]
> 1. In the `Receipt` and `Payments` tables, do we have a specific column mapping that uniquely links to the student `Session` or `FinancialYear`? (e.g. `DbID`?)
> 2. Are `FeeCategory` and `FeeCaption` the primary drivers for income categorization? We will need to map these to specific Ledger Accounts. Do we have a chart of accounts to use, or should I create a standard school chart of accounts?
> 3. Does the legacy ERP already have a double-entry accounting structure in the `Accounts` table, or is it single-entry that we must convert to double-entry?

## Completed Changes

### Project Setup
#### [NEW] [SchoolERP.sln](file:///c:/work folder/account/SchoolERP.sln)
- Created the Modular Monolith structure as requested.
- Added `Domain`, `Application`, `Infrastructure`, `Contracts`, `Api`, `Web` (Blazor), `UI.Shared`, and `Tests` projects.

### Data Discovery
#### [NEW] [data_dictionary.md](file:///c:/work folder/account/data_dictionary.md)
- Exported the complete schema (104 tables) of the legacy `SchoolDB`.
- Categorized tables by module (Finance, Students, Academics, Transport, etc.).

#### [NEW] [financial_data_source_map.md](file:///c:/work folder/account/financial_data_source_map.md)
- Isolated financially relevant tables: `Accounts`, `Bank`, `Bills`, `FeeSetup`, `Payments`, `Receipt`, `ReceiptDtls`, `TxDetails`, etc.
- Identified primary keys and relationships (e.g., `AutoID`, `DbID`, `RecID`).

## Next Steps (Phase 2 - Accounting Domain)

Once approved, I will begin building the Core Accounting Domain model inside `SchoolERP.Domain/Accounting/`:
1. `FinancialYear` and `AccountingPeriod`
2. `AccountGroup` and `LedgerAccount` (Chart of Accounts)
3. `VoucherType`, `Voucher` and `VoucherLine`
4. `JournalEntry` and `JournalEntryLine`

## Verification Plan

### Automated Tests
- Create xUnit tests to validate the `Voucher` and `JournalEntry` invariants (e.g. Total Debit == Total Credit).

### Manual Verification
- Will ask you to inspect the Domain Entities for exact compliance with real accounting standards before implementing the Application and Infrastructure persistence layers.
