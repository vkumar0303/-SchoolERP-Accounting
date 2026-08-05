# EF Core Accounting Persistence Foundation

This plan establishes the EF Core persistence foundation for the Accounting module, strictly following the domain-driven design principles outlined.

## User Review Required

> [!WARNING]
> **Check Constraints for JournalEntryLine**: I will add an explicit SQL Server check constraint `CK_JournalEntryLine_DebitCredit` enforcing `(DebitAmount > 0 AND CreditAmount = 0) OR (CreditAmount > 0 AND DebitAmount = 0)`.
>
> **Domain Modifications**: I will add non-public (`protected` or `private`) parameterless constructors to domain entities (`Organization`, `Branch`, `FinancialYear`, `AccountingPeriod`, `AccountGroup`, `LedgerAccount`, `Voucher`) so that EF Core can materialize them cleanly without weakening existing domain invariants.

## Open Questions

None at this time. The requirements are clear and constrained strictly to persistence without touching legacy tables.

## Proposed Changes

### SchoolERP.Infrastructure

Summary: Install EF Core and add context and configurations.

#### [NEW] `SchoolERP.Infrastructure.csproj` (Update)
- Add `Microsoft.EntityFrameworkCore.SqlServer`
- Add `Microsoft.EntityFrameworkCore.Design`

#### [NEW] `src/SchoolERP.Infrastructure/Persistence/SchoolErpDbContext.cs`
- Expose DbSets for accounting entities.
- Override `OnModelCreating` to apply configurations from the assembly.

#### [NEW] EntityTypeConfigurations in `src/SchoolERP.Infrastructure/Persistence/Configurations/`
- `OrganizationConfiguration.cs`: Map collections via backing fields, configure `Branches`, `FinancialYears`, `AccountGroups`, `LedgerAccounts` as `HasMany`.
- `BranchConfiguration.cs`: Unique index on `OrganizationId` + `Code`.
- `FinancialYearConfiguration.cs`: `DateOnly` for Start/EndDate.
- `AccountingPeriodConfiguration.cs`: `DateOnly` for Start/EndDate. Index on `FinancialYearId`, `StartDate`, `EndDate`.
- `AccountGroupConfiguration.cs`: Self-referencing FK (`ParentGroupId`) with `DeleteBehavior.Restrict`. Unique index on `OrganizationId` + `AccountCode`.
- `LedgerAccountConfiguration.cs`: Unique index on `OrganizationId` + `AccountCode`.
- `VoucherConfiguration.cs`: Unique index on `OrganizationId` + `FinancialYearId` + `VoucherType` + `VoucherNumber`. String max lengths. Map `ReversalOfVoucherId` self-reference with `Restrict`.
- `JournalEntryConfiguration.cs`: 1:1 mapping with Voucher via `builder.HasOne().WithOne().HasForeignKey<JournalEntry>(j => j.VoucherId)`. `Restrict` for Reversal self-references.
- `JournalEntryLineConfiguration.cs`: `decimal(18,2)` precision. SQL Check constraint for `DebitAmount` and `CreditAmount`.

### SchoolERP.Domain

Summary: Add parameterless constructors for EF Core materialization.

#### [MODIFY] Domain Entities
Add `protected [Entity]() {}` to:
- `Organization.cs`
- `Branch.cs`
- `FinancialYear.cs`
- `AccountingPeriod.cs`
- `AccountGroup.cs`
- `LedgerAccount.cs`
- `Voucher.cs`

### SchoolERP.IntegrationTests

Summary: Create comprehensive integration tests.

#### [NEW] `tests/SchoolERP.IntegrationTests/AccountingPersistenceTests.cs`
- Use SQL Server LocalDB (`(localdb)\MSSQLLocalDB`).
- Integration Test: Organization / COA Round Trip.
- Integration Test: Voucher Round Trip.
- Integration Test: Posted Transaction Round Trip.
- Integration Test: Reversal Round Trip.
- Integration Test: Voucher Number Uniqueness (DB level rejection).
- Integration Test: One Journal Per Voucher (DB level rejection).
- Integration Test: Journal Line Constraint (DB level rejection).

## Verification Plan

### Automated Tests
- Run `dotnet test` to execute all unit tests and the newly created SQL Server LocalDB integration tests.

### Manual Verification
- Generate migration `InitialAccountingPersistence`.
- Verify the generated SQL contains correct tables, `decimal(18,2)`, `date` columns, constraints, unique indexes, and no legacy references.
- Verify the `git status` shows no unexpected files (like `*.mdf`).
