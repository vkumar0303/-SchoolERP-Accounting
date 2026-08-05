# Voucher Numbering Architecture

## Overview
Voucher numbers in SchoolERP are generated automatically using a pessimistic-like retry strategy leveraging optimistic concurrency through EF Core and SQL Server's `rowversion`. The system never relies on in-memory locks, making it safe for clustered API deployments.

## Format
Voucher numbers are generated dynamically on demand, using a standard format:
`{PREFIX}/{FINANCIAL_YEAR}/{NUMBER:000000}`

### Example
- Receipt: `REC/2026-27/000001`
- Payment: `PAY/2026-27/000001`
- Journal: `JV/2026-27/000001`
- Contra: `CON/2026-27/000001`

Prefix generation is strictly centralized inside the `VoucherNumberFormatter` and deterministic based on the underlying `VoucherType`. Prefixes are not persisted to avoid redundancy.

## Constraints
- Maximum Sequence: `999999` (v1 limitation). Allocation will explicitly throw if exceeded rather than overflowing or wrapping to 0.
- Sequences are scoped by `OrganizationId` + `FinancialYearId` + `VoucherType`.

## Allocation and Concurrency (The Allocator)
`VoucherNumberSequence` represents the sequence counter inside the domain, enforcing rules like maximum count.
`VoucherNumberAllocator` (Infrastructure) coordinates the actual increment with the SQL database and orchestrates conflict retries. 

### First-Row Race
Since EF's `Add` doesn't evaluate sequence existence atomically with an update, multiple threads could attempt to create the first row for a sequence (Organization, Year, Type) at the same exact time.
This is guarded by a Unique Database Constraint `IX_VoucherNumberSequences_OrganizationId_FinancialYearId_VoucherType`. If two threads race, one wins, the other hits a `DbUpdateException`. The retry logic handles this exception, loads the row created by the winning thread, and increments it normally.

### Optimistic Concurrency 
Updates to the `LastNumber` property are guarded by a `rowversion` column. Concurrent updates will result in a `DbUpdateConcurrencyException`, triggering a retry (maximum 5 attempts) to reload and re-allocate. 

## Gaps
If a transaction fails or rolls back, the allocated voucher number is lost. The sequence does not rewind. Gap reuse is explicitly unsupported in this architecture to simplify concurrency and scaling.
