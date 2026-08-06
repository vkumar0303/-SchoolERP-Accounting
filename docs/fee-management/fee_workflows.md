# Fee Workflow Diagrams

## 1. Fee Assignment & Demand Generation

```mermaid
sequenceDiagram
    participant Admin
    participant FeeMod as Fee Module
    participant AccEng as Accounting Engine

    Admin->>FeeMod: Assign FeeStructure (Class 10, Gen)
    FeeMod->>FeeMod: Map Structure to Students
    Admin->>FeeMod: Generate Term 1 Demand
    FeeMod->>FeeMod: Create FeeDemand per student
    FeeMod->>AccEng: Emit(Journal: Dr Receivable, Cr Income)
    AccEng-->>FeeMod: Success (VoucherID)
```

## 2. Standard Fee Collection

```mermaid
sequenceDiagram
    participant Cashier
    participant FeeMod as Fee Module
    participant AccEng as Accounting Engine

    Cashier->>FeeMod: Collect $1000 Cash for Term 1
    FeeMod->>FeeMod: Validate FeeDemand
    FeeMod->>FeeMod: Create FeeReceipt & Allocations
    FeeMod->>AccEng: Emit(Receipt: Dr Cash, Cr Receivable)
    AccEng-->>FeeMod: Success
    FeeMod-->>Cashier: Print Receipt
```

## 3. Concession Approval Workflow

```mermaid
sequenceDiagram
    participant Parent
    participant Admin
    participant Principal
    participant FeeMod as Fee Module
    participant AccEng as Accounting Engine

    Parent->>Admin: Request 50% Concession
    Admin->>FeeMod: Draft Concession Request
    FeeMod-->>Principal: Pending Approval
    Principal->>FeeMod: Approve Concession
    FeeMod->>FeeMod: Reduce FeeDemand Due Amount
    FeeMod->>AccEng: Emit(Journal: Dr Discount Exp, Cr Receivable)
    AccEng-->>FeeMod: Concession Recorded Financially
```

## 4. Refund Workflow

```mermaid
sequenceDiagram
    participant Accountant
    participant FeeMod as Fee Module
    participant AccEng as Accounting Engine

    Accountant->>FeeMod: Refund Caution Deposit
    FeeMod->>FeeMod: Validate student has Refundable Balance
    FeeMod->>AccEng: Emit(PaymentVoucher: Dr Refundable Liab, Cr Bank)
    AccEng-->>FeeMod: Success
    FeeMod-->>Accountant: Refund Processed
```
