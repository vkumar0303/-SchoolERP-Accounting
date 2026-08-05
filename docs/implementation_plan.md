# Task 2.1: Implement Accounting Primitives

We will build the foundational C# domain entities for the new School ERP Accounting Module in `SchoolERP.Domain`. 

## Goal Description
Implement the core organizational and temporal boundaries for the accounting system. This aligns with the "Accounting primitives + Organization/Branch, FinancialYear + AccountingPeriod" sequence (Task 2.1).

## User Review Required
> [!NOTE]
> Please review the proposed Entity structures below. They reflect the multi-organization/branch architecture and configurable financial years approved in the design phase. 

## Open Questions
None. All structural decisions for this phase have been made.

## Proposed Changes

### SchoolERP.Domain

#### [NEW] [src\SchoolERP.Domain\Shared\Entity.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Shared/Entity.cs)
- Base class for domain entities providing Id and auditable fields (CreatedAt, UpdatedAt).

#### [NEW] [src\SchoolERP.Domain\Accounting\Organization.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/Organization.cs)
- `Id`, `Name`, `LegalName`, `PAN`, `GSTIN`, `Address`, `BaseCurrency`, `FiscalYearStartMonth`.
- Collection of `Branch` and `FinancialYear`.

#### [NEW] [src\SchoolERP.Domain\Accounting\Branch.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/Branch.cs)
- `Id`, `OrganizationId`, `Name`, `Code`.

#### [NEW] [src\SchoolERP.Domain\Accounting\FinancialYear.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/FinancialYear.cs)
- `Id`, `OrganizationId`, `Name`, `StartDate`, `EndDate`, `Status`.
- Methods to check if the year is open.
- Collection of `AccountingPeriod`.

#### [NEW] [src\SchoolERP.Domain\Accounting\FinancialYearStatus.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/FinancialYearStatus.cs)
- `Open`, `Closing`, `Closed`.

#### [NEW] [src\SchoolERP.Domain\Accounting\AccountingPeriod.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/AccountingPeriod.cs)
- `Id`, `FinancialYearId`, `Name`, `StartDate`, `EndDate`, `Status`.
- Methods to check if the period is open or locked.

#### [NEW] [src\SchoolERP.Domain\Accounting\AccountingPeriodStatus.cs](file:///c:/work folder/account/src/SchoolERP.Domain/Accounting/AccountingPeriodStatus.cs)
- `Open`, `Locked`, `Closed`.

## Verification Plan

### Automated Tests
- I will create unit tests in `SchoolERP.Domain.Tests` to verify:
  - Defaulting behavior (e.g., FiscalYearStartMonth defaults to 4).
  - FinancialYear status checks (e.g., Cannot close if periods are open).
  - Validation of overlapping AccountingPeriods (if applicable in logic, though initially we will just define the models).

### Manual Verification
- Code review of the created classes to ensure they accurately reflect the design documents.
