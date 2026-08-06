# ERP Financial Integration Specification

## 1. Executive Summary
The objective of Phase 5 is to fully integrate the newly engineered robust, double-entry Accounting Engine with the broader operational modules of the School ERP. The Accounting Engine serves as the immutable financial single source of truth for the organization. No ERP module shall maintain its own distinct financial balances; instead, all business activities with financial impacts will systematically translate into strict accounting entries (Vouchers and Journals).

## 2. Business Objectives
* **Unified Financial Truth**: Ensure that every financial action (fee collection, payroll, asset purchase) accurately updates the General Ledger, Trial Balance, P&L, and Balance Sheet in real time.
* **Operational Automation**: Eliminate manual data entry for routine operations by automatically generating accounting Vouchers directly from ERP business events.
* **Audit-Proof Immutability**: Guarantee that financial records cannot be manipulated or deleted, using strict reversal mechanisms to handle corrections.
* **Multi-Branch Tracking**: Automate campus-level isolation of revenues and expenses for accurate branch-level profitability reporting.

## 3. Existing ERP Overview
The existing ERP handles numerous school processes, including:
* Admissions and Student Management
* Fee Management
* Payroll and HR
* Inventory, Purchasing, and Vendor Management
* Hostel and Transport Services
* Administration and Library
Historically, these modules often functioned in silos, requiring manual reconciliation to generate financial reports.

## 4. Accounting Engine Overview
The V1.1 Accounting Engine is a Domain-Driven Design (DDD) architecture featuring:
* A strict Double-Entry Posting Engine that rejects unbalanced journals.
* Financial Year and Accounting Period constraints.
* A mathematical Reversal Engine for error correction.
* CQRS-based read models deriving the GL, TB, P&L, and Balance Sheet dynamically in SQL without N+1 query latency.

## 5. Integration Philosophy
1. **The Accounting Engine is Supreme**: It remains the single financial source of truth.
2. **Read-Only Independence**: Business modules MUST NEVER write directly to journals or ledgers. 
3. **Structured Flow**: Business Event $\rightarrow$ Validation $\rightarrow$ Voucher Generation $\rightarrow$ Posting Engine $\rightarrow$ Journal $\rightarrow$ Reports.
4. **Correction via Reversal**: Financial history is NEVER deleted. Corrections occur exclusively through controlled accounting entries (Reversals).

## 6. Event-Driven Accounting Architecture
The integration relies on an event-driven flow. When a module (e.g., Fee Management) registers a business event (e.g., `FeeCollectedEvent`), a dedicated integration handler subscribes to this event, maps the business data to the appropriate Debit and Credit ledgers, generates a Voucher, and calls the Accounting Posting Service. 

## 7. Module Integration Strategy
Integration will proceed iteratively, module by module, starting with the highest-volume financial drivers (Fees and Payroll), followed by asset and expense drivers (Inventory, Purchase, Transport, Hostel). This minimizes risk and delivers immediate business value.

## 8. Business Rules
* **Permissions**: Strict Role-Based Access Control (RBAC). Only the Accounting Engine can finalize financial state.
* **Validation**: Integration handlers must ensure that all references (e.g., Student IDs, Vendor IDs) exist and are active before attempting to post a Voucher.
* **Fail-Safe**: If the Accounting Engine rejects a Voucher (e.g., due to a closed financial period), the upstream business transaction MUST roll back. Distributed transaction integrity is paramount.

## 9. Future Roadmap
* Phase 5.x: Serial implementation of all operational modules.
* Phase 6: Operational Reports (Aging, Day Book).
* Phase 7: Blazor UI presentation layer.
* Phase 8: Advanced AI layer for predictive insights and natural language financial analytics.
