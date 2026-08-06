# Fee Domain Model

## Core Entities

### 1. FeeHead
* **Purpose**: Represents a specific type of charge (e.g., Tuition Fee, Library Fee).
* **Responsibilities**: Defines the name, refundability, and taxability of a fee component.
* **Relationships**: Linked to `FeeStructure`. Maps 1:1 with an Income `LedgerAccount`.

### 2. FeeStructure & Installment
* **Purpose**: A template of fees applied to a specific Class/Category.
* **Responsibilities**: Groups multiple `FeeHead`s and splits them into chronological `Installment`s (e.g., Term 1, Term 2).
* **Relationships**: Contains many `Installment`s. Assigned to `StudentFeeAssignment`.

### 3. AcademicSession
* **Purpose**: Temporal boundary for educational operations.
* **Responsibilities**: Defines Start Date, End Date, and Active status.
* **Relationships**: Usually aligns with a `FinancialYear`.

### 4. StudentFeeAssignment
* **Purpose**: Binds a student to a specific `FeeStructure` for a session.
* **Responsibilities**: Tracks total expected fees, concessions applied, and overall outstanding status.
* **Aggregate Root**: Manages generation of `FeeDemand`s for the student.

### 5. FeeDemand (Invoice)
* **Purpose**: Represents an amount due from a student for a specific installment.
* **Responsibilities**: Tracks Due Date, Grace Period, Amount Due, Amount Paid.
* **Invariants**: `AmountPaid` cannot exceed `AmountDue` (overpayments flow to Advance).

### 6. FeeReceipt
* **Purpose**: A record of payment received from the student/parent.
* **Responsibilities**: Captures Payment Mode, Amount, Date, Reference (Cheque/Txn ID).
* **Aggregate Root**: Enforces that Total Receipt Amount = Sum of Allocations.

### 7. FeeReceiptAllocation
* **Purpose**: Determines exactly which `FeeHead` and `FeeDemand` a receipt is paying off.
* **Relationships**: Child of `FeeReceipt`. Links to `FeeDemand`.

### 8. Concession / Scholarship
* **Purpose**: Authorized reduction in fee demand.
* **Invariants**: Must be approved. Cannot exceed the demand amount.

### 9. LateFee / Fine
* **Purpose**: Penalty added to a demand for crossing the Grace Period.
* **Invariants**: Generates a new `FeeDemand` line item dynamically.

## Business Rules
* **Due Dates & Grace Periods**: Late fees only calculate after `DueDate + GracePeriodDays`.
* **Advance Payments**: Unallocated receipt amounts are stored in a designated Advance wallet/ledger and automatically consumed by future demands.
* **Receipt Cancellation**: Creates a compensating Reversal Receipt. Never deletes the original.
* **Refunds**: Only refundable `FeeHead`s (e.g., Caution Deposit) or proven overpayments can be refunded.
