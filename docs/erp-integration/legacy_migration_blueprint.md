# Legacy Migration Blueprint

This document outlines the strategy for migrating 10 years of historical operational data from the legacy ERP tables into the new strict Double-Entry Accounting Engine.

## 1. Migration Strategy Overview
Because the old system allowed disjointed financial entries without strict double-entry balancing, we cannot blindly migrate 1:1 row copies. Instead, we must perform an **ETL (Extract, Transform, Load)** translation that converts legacy operational transactions (e.g., `tbl_FeeReceipts`) into properly structured `Vouchers` and `JournalEntries`.

## 2. Master Data Migration
Before any transactions can be migrated, the foundational structures must be established.
1. **Organizations & Branches**: Map legacy `SchoolID` to `Organization` and `Branch`.
2. **Financial Years & Periods**: Generate continuous Financial Years spanning the 10-year historical dataset.
3. **Chart of Accounts**: Map legacy loosely-coupled account codes into the new hierarchical `AccountGroup` and `LedgerAccount` structure.
4. **Sub-Ledgers**: Migrate Students, Employees, and Vendors. 

## 3. Opening Balance Generation
For the very first historical Financial Year being migrated:
1. Extract the earliest known verified closing balances from the legacy system.
2. Generate an **Opening Journal Voucher**.
3. Debit all Asset/Expense accounts, Credit all Liability/Income/Equity accounts.
4. Verify the Opening Journal balances to 0.

## 4. Transaction Migration Mappings

| Legacy Table | Legacy Action | New Accounting Destination | Migration Logic |
|---|---|---|---|
| `tbl_FeeReceipts` | Cash/Bank Received | `Receipt Voucher` + `Journal` | Debit Bank, Credit Student Receivable (or Fee Income if direct). |
| `tbl_FeeInvoices` | Fee Demand Generated | `Journal Voucher` + `Journal` | Debit Student Receivable, Credit Fee Income. |
| `tbl_SalaryPayments`| Salary Paid to Staff | `Payment Voucher` + `Journal` | Debit Salary Payable, Credit Bank. |
| `tbl_VendorPayments`| Bill Paid | `Payment Voucher` + `Journal` | Debit Accounts Payable, Credit Bank. |
| `tbl_ExpenseVouchers`| Misc Expense | `Journal Voucher` + `Journal` | Debit Expense Ledger, Credit Cash/Bank. |
| `tbl_Contra` | Bank Transfer | `Contra Voucher` + `Journal` | Debit Receiving Bank, Credit Sending Bank. |

## 5. Validation Approach
* **Trial Balance Check**: After migrating each historical Financial Year, a Trial Balance must be generated. If `Total Debit != Total Credit`, the migration script halts and flags the un-balanced legacy records for manual resolution.
* **Orphan Records**: Legacy receipts without a valid Student ID or Bank ID will be mapped to designated "Suspense Accounts" for future manual reconciliation.

## 6. Exception Handling
Financial history in the legacy system that is mathematically broken (e.g., one-sided entries) will trigger an `UnbalancedMigrationException`. The migration engine will output an exception log mapping the legacy row ID, allowing business analysts to construct a balancing adjustment entry before retrying the migration.
