# Fee Reporting Specification

The Fee Management Module provides operational reporting. (Note: True financial statements like Balance Sheet remain the domain of the Accounting Engine).

## 1. Student Ledger
* **Purpose**: Full chronological view of a student's demands, receipts, concessions, and balance.
* **Users**: Parents, Cashiers, Administrators.
* **Filters**: Student ID, Academic Session.
* **Accounting Dependency**: Matches strictly with the Sub-Ledger for the specific Student in the General Ledger.

## 2. Daily Collection Report
* **Purpose**: Summarizes money collected on a specific day, split by payment mode (Cash, Cheque, Online) to facilitate end-of-day bank deposits.
* **Users**: Cashier, Accountant.
* **Filters**: Date Range, Payment Mode, Cashier ID.
* **Grouping**: By Payment Mode.

## 3. Defaulter List (Outstanding Fees)
* **Purpose**: Identifies students who have crossed their Grace Period for specific Demands.
* **Users**: Class Coordinators, Administrators.
* **Filters**: Class, Section, Overdue Days > X, Academic Session.
* **Sorting**: Descending by Total Outstanding.

## 4. Head-wise Collection Report
* **Purpose**: Analyzes revenue generated per Fee Head (e.g., Total collected for Tuition vs Total collected for Library).
* **Users**: Principal, Auditor, Accountant.
* **Grouping**: By Fee Head.
* **Accounting Dependency**: Must perfectly reconcile with the period movements of the respective Income Ledgers in the Trial Balance.

## 5. Concession & Scholarship Summary
* **Purpose**: Tracks how much potential revenue was written off via discounts.
* **Users**: Principal, Management.
* **Filters**: Concession Type, Approver, Date Range.
* **Accounting Dependency**: Reconciles with the Discount Expense ledgers.
