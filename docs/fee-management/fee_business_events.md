# Fee Business Event Catalogue

| Event ID | Business Event | Trigger | Validation | Financial Impact | Reversible | User Permissions |
|---|---|---|---|---|---|---|
| F-EV-01 | **Fee Structure Assigned** | Student Admission / Session Start | Student must be Active | No (Setup Phase) | Yes | Admin, Admission |
| F-EV-02 | **Installment Demand Generated** | Scheduled Job / Term Start | Assignment exists | **Yes** | Yes | Auto / Admin |
| F-EV-03 | **Fee Collected (Cash/Bank)** | Cashier submits payment | Amount > 0 | **Yes** | Yes | Cashier, Parent (Online) |
| F-EV-04 | **Partial Payment Received** | Cashier submits payment | Amount < Demand Due | **Yes** | Yes | Cashier, Parent |
| F-EV-05 | **Overpayment Received** | Cashier submits payment | Amount > Total Outstanding | **Yes** | Yes | Cashier, Parent |
| F-EV-06 | **Late Fee Applied** | Scheduled Job evaluates due dates | Date > Due + Grace | **Yes** | Yes | Auto |
| F-EV-07 | **Concession Approved** | Principal signs off on waiver | Amount <= Outstanding Demand | **Yes** | Yes | Principal, Admin |
| F-EV-08 | **Fee Refunded** | Accountant processes refund | Student has advance / refundable deposit | **Yes** | Yes | Accountant, Admin |
| F-EV-09 | **Receipt Cancelled** | Cashier identifies immediate mistake | Same day cancellation | **Yes** (Reverses F-EV-03) | No | Cashier (Same day) |
| F-EV-10 | **Receipt Reversed** | Accountant identifies historical mistake | Cross-day reversal | **Yes** (Reverses F-EV-03) | No | Accountant |
