# Integration Sequence Diagrams

These diagrams illustrate the interactions between the Business Modules, the Accounting Engine, and the Database.

## 1. Fee Collection

```mermaid
sequenceDiagram
    participant User as Cashier
    participant FeeMod as Fee Module
    participant IntHnd as Integration Handler
    participant AccEng as Accounting Engine
    participant DB as Database

    User->>FeeMod: Collect Fee (Student X, $500, Cash)
    FeeMod->>FeeMod: Validate Invoice & Outstanding
    FeeMod->>DB: Save FeeReceipt Record
    FeeMod->>IntHnd: Emit FeeCollectedEvent
    IntHnd->>IntHnd: Map Debits (Cash) & Credits (Student Rec.)
    IntHnd->>AccEng: Post(ReceiptVoucher, Journal)
    AccEng->>AccEng: Validate Double-Entry & Period constraints
    AccEng->>DB: Save Voucher, Journal, & Posting
    AccEng-->>IntHnd: Success (VoucherID)
    IntHnd-->>FeeMod: Update FeeReceipt with VoucherID
    FeeMod-->>User: Receipt Generated
```

## 2. Reversal (Fee Refund or Cancellation)

```mermaid
sequenceDiagram
    participant Admin
    participant FeeMod as Fee Module
    participant AccEng as Accounting Engine
    participant RevSvc as Reversal Service

    Admin->>FeeMod: Cancel Fee Receipt #1024
    FeeMod->>FeeMod: Verify permissions
    FeeMod->>FeeMod: Mark internal record 'Cancelled'
    FeeMod->>AccEng: ReverseVoucher(OriginalVoucherID, "Data Entry Error")
    AccEng->>RevSvc: Generate Reversal
    RevSvc->>RevSvc: Swap Debits & Credits
    RevSvc->>AccEng: Save Reversal Voucher & Journal
    AccEng-->>FeeMod: Reversal Completed
    FeeMod-->>Admin: Cancellation Successful
```

## 3. Salary Processing

```mermaid
sequenceDiagram
    participant HR as HR Admin
    participant PayMod as Payroll Module
    participant AccEng as Accounting Engine

    HR->>PayMod: Run Monthly Payroll
    PayMod->>PayMod: Calculate Gross, Deductions, Net
    PayMod->>DB: Save Payroll run
    PayMod->>AccEng: Post(JournalVoucher: Debit SalaryExp, Credit SalaryPayable)
    AccEng-->>PayMod: Success
    
    HR->>PayMod: Disburse Salaries (Bank Transfer)
    PayMod->>AccEng: Post(PaymentVoucher: Debit SalaryPayable, Credit Bank)
    AccEng-->>PayMod: Success
```

## 4. Inventory Purchase

```mermaid
sequenceDiagram
    participant Store as Store Manager
    participant InvMod as Inventory Module
    participant AccEng as Accounting Engine

    Store->>InvMod: Receive Goods (GRN)
    InvMod->>AccEng: Post(Journal: Debit InventoryAsset, Credit GRNClearing)
    AccEng-->>InvMod: Success
    
    Store->>InvMod: Enter Vendor Invoice
    InvMod->>AccEng: Post(Journal: Debit GRNClearing, Credit AccountsPayable)
    AccEng-->>InvMod: Success
```
