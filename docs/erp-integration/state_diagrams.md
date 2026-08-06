# State Diagrams

This document defines the strict lifecycles of core domain entities within the integrated ERP architecture.

## 1. Voucher Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Draft: Created by Module
    Draft --> Submitted: Module Finalization
    Submitted --> Approved: Authorized by Admin/Manager
    Approved --> Posted: Processed by Accounting Engine
    
    Draft --> Rejected: Validation Failed
    Submitted --> Rejected: Authorization Denied
    
    Posted --> Reversed: AccountingReversalService Invoked
    
    Reversed --> [*]
    Rejected --> [*]
```

## 2. Business Event Lifecycle (e.g. Fee Invoice)

```mermaid
stateDiagram-v2
    [*] --> Pending: Invoice Generated
    Pending --> PartiallyPaid: Partial Fee Collected
    Pending --> Paid: Full Fee Collected
    PartiallyPaid --> Paid: Remaining Balance Collected
    
    Pending --> Cancelled: Admin Override
    PartiallyPaid --> Cancelled: Admin Override (Requires Refund/Reversal)
    Paid --> Cancelled: Admin Override (Requires Refund/Reversal)
    
    Cancelled --> [*]
```

## 3. Migration Record Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Extracted: Read from Legacy DB
    Extracted --> Transformed: Mapped to Double-Entry
    Transformed --> Validated: Trial Balance Pre-check
    
    Validated --> Loaded: Saved to New Database
    Validated --> Exception: Validation Failed (e.g., missing Student)
    
    Exception --> Transformed: Manual Correction Applied
    
    Loaded --> [*]
```
