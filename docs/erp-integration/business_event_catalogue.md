# Business Event Catalogue

This catalogue defines every business event occurring within the ERP that requires tracking. 

| Event ID | Module | Business Description | Trigger | Financial Impact | Voucher Type | Approval Required | Reversible | Priority |
|---|---|---|---|---|---|---|---|---|
| ADM-001 | Admission | Application Fee Paid | Application Form Submission | Yes | Receipt | No (Auto) | Yes | High |
| ADM-002 | Admission | Student Admitted | Principal Approval | No | None | Yes | Yes | Medium |
| FEE-001 | Fee | Scheduled Fee Generation | Term Start Batch Job | Yes | Journal | No (Auto) | Yes | High |
| FEE-002 | Fee | Fee Collected (Cash/Bank) | Cashier Entry / Gateway Success | Yes | Receipt | No (Auto) | Yes | High |
| FEE-003 | Fee | Fee Refunded | Admin Approval | Yes | Payment | Yes | Yes | Medium |
| FEE-004 | Fee | Concession/Discount Applied | Scholarship Approval | Yes | Journal | Yes | Yes | High |
| PAY-001 | Payroll | Salary Generated | Monthly Payroll Run | Yes | Journal | Yes | Yes | High |
| PAY-002 | Payroll | Salary Disbursed | Bank Transfer Success | Yes | Payment | Yes | Yes | High |
| PAY-003 | Payroll | Staff Advance Issued | HR Approval | Yes | Payment | Yes | Yes | Medium |
| HR-001  | HR | Employee Onboarded | HR Data Entry | No | None | No | No | Low |
| INV-001 | Inventory | Purchase Order Raised | Procurement Entry | No | None | Yes | Yes | Medium |
| INV-002 | Inventory | Goods Receipt Note (GRN) | Store Keeper Verification | Yes | Journal | No (Auto) | Yes | High |
| INV-003 | Inventory | Stock Issued to Dept | Issue Slip Generated | Yes | Journal | No (Auto) | Yes | Medium |
| PUR-001 | Purchase | Vendor Invoice Received | Accounts Entry | Yes | Journal | Yes | Yes | High |
| PUR-002 | Purchase | Vendor Payment Made | Accounts Entry | Yes | Payment | Yes | Yes | High |
| HST-001 | Hostel | Hostel Fee Generated | Allotment Confirmation | Yes | Journal | No (Auto) | Yes | Medium |
| HST-002 | Hostel | Hostel Fine Imposed | Warden Entry | Yes | Journal | No | Yes | Low |
| TRN-001 | Transport | Transport Route Assigned | Admin Entry | Yes | Journal | No | Yes | Medium |
| LIB-001 | Library | Late Book Fine Imposed | Librarian Entry / System | Yes | Journal | No | Yes | Low |
| LIB-002 | Library | Fine Collected | Cashier Entry | Yes | Receipt | No | Yes | Low |
| EXM-001 | Examination| Exam Fee Collected | Cashier Entry / Gateway | Yes | Receipt | No | Yes | High |
| ATT-001 | Attendance | Staff Leave Without Pay | HR Processing | Yes | Journal | Yes | Yes | Medium |

*(Note: This catalogue is intended to eventually expand to 100-200 discrete events across the ERP lifecycle.)*
