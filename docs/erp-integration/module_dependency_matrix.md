# Module Dependency Matrix

This document outlines the hierarchical and temporal dependencies between ERP modules and the core Accounting Engine.

## Dependency Hierarchy

```mermaid
graph TD
    A[Student / Admissions] --> F[Fee Management]
    A --> H[Hostel Management]
    A --> T[Transport Management]
    A --> L[Library Management]
    
    HR[HR / Employee] --> P[Payroll]
    HR --> I[Inventory (Staff Issuance)]
    
    V[Vendors] --> PR[Purchase]
    PR --> I
    
    F --> ACC[ACCOUNTING ENGINE]
    H --> ACC
    T --> ACC
    L --> ACC
    P --> ACC
    PR --> ACC
    I --> ACC
    
    ACC --> REP[Operational Reports]
    ACC --> FS[Financial Statements - GL, TB, P&L, BS]
```

## Shared Entities

| Entity | Master Module | Shared With | Accounting Impact |
|---|---|---|---|
| **Student** | Admissions | Fee, Hostel, Transport, Library | Sub-ledger mapping for Receivables |
| **Employee** | HR | Payroll, Inventory, Transport | Sub-ledger mapping for Payables / Advances |
| **Vendor** | Purchase | Inventory, Accounting | Sub-ledger mapping for Accounts Payable |
| **Organization/Branch** | Administration | ALL MODULES | Strict isolation dimension in all Journal Entries |
| **Financial Year** | Accounting | ALL MODULES | Strict temporal bounding for all transactions |

## Financial Dependencies

1. **Downstream Only**: The Accounting Engine strictly consumes events. It does not dictate business flow (e.g., Accounting doesn't decide *if* a student should be promoted; it only records the financial impact when Fee generates the invoice).
2. **Upstream Referencing**: Every `JournalEntry` must contain foreign key metadata pointing back to the upstream event (e.g., `ReferenceId = FeeReceipt_10243`, `ReferenceType = "FeeReceipt"`). This is critical for drill-down reporting.
3. **No Circular Dependencies**: Business modules cannot query the Accounting Engine to make operational decisions. If Fee needs to know a student's outstanding balance, it should query the Fee module's invoice records, NOT the General Ledger. The GL is for financial reporting, not operational state management.
