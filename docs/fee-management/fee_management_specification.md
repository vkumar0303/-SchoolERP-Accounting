# Fee Management Functional Specification

## 1. Business Objectives
The Fee Management Module aims to automate the entire fee lifecycle for the institution. From dynamic fee structure definitions and term-wise demand generation to multi-channel collection, concessions, and refunds. Most crucially, this module must tightly integrate with the strict Double-Entry Accounting Engine (V1.1), acting as the primary source of revenue generation without bypassing financial controls.

## 2. Users
* **Cashier**: Processes daily counter receipts and queries outstanding dues.
* **Accountant**: Reviews fee collections, manages bank reconciliations, handles refunds and reversals.
* **Administrator**: Configures Fee Heads, Structures, and Academic Sessions.
* **Principal / Management**: Approves waivers/concessions, views high-level collection analytics.
* **Parents / Students**: Views demands, pays fees via online gateway.

## 3. Functional Scope
* **Configuration**: Define Academic Sessions, Fee Categories (e.g., General, Staff Ward), and Fee Heads (e.g., Tuition, Transport).
* **Assignment**: Assign fee structures to students based on class and category.
* **Demand Generation**: Automatically generate installments (demands) based on the session timeline.
* **Collection**: Record payments (Cash, Cheque, Online, POS), supporting partial and advance payments.
* **Discounts**: Manage concessions, scholarships, and sibling discounts securely.
* **Fines**: Auto-calculate and apply late fees.

## 4. Module Overview & Lifecycle
1. **Definition**: Admin sets up `FeeStructure` and links `FeeHead`s.
2. **Assignment**: `StudentFeeAssignment` links a structure to a student for an `AcademicSession`.
3. **Demand**: `FeeDemand` (Invoice) is generated. *This triggers an Accounting Journal.*
4. **Collection**: `FeeReceipt` is generated. *This triggers an Accounting Receipt Voucher.*
5. **Reconciliation**: Payments are allocated to specific demands and heads.

## 5. Integration with Student Management
The module heavily relies on Student Profile status (Active, Withdrawn, Promoted). Admissions trigger automatic initial fee demands, while student withdrawal halts future installment generation and triggers refund/due evaluations.

## 6. Integration with Accounting
Fee operations are completely decoupled from General Ledger generation. The Fee Module emits business events (`FeeCollectedEvent`, `FeeDemandGeneratedEvent`). An Integration Handler translates these into strict `Vouchers` (Receipt/Journal), mapping them to appropriate Ledgers, and posting them to the `Accounting Engine`. The Fee Module NEVER writes directly to `JournalEntry`.

## 7. Future Extensibility
The architecture must support dynamic additions like Mobile App payments, dynamic tax/GST applicability if regulations change, and integration with dynamic Route-based Transport fee structures.

## 8. Non-Functional Requirements
* **Scalability**: Capable of processing 10,000+ student demands simultaneously at term start.
* **Concurrency**: Prevent double-payments if a parent pays online at the exact moment a cashier takes cash.
* **Auditability**: Strict tracking of who collected, cancelled, or reversed fees.
