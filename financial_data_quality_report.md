# Financial Data Quality Report

## Findings
- **Receipt Amount Mismatches**: 45 out of 64292 receipts fail strict AmountPaid == SUM(Amount) equality.
- **Accounts Duplicates**: `Accounts` contains duplicate `Acc_ID` values that can multiply joins if not filtered by `Dormant` / `ModTime`.
- **Pay_Head Duplicates**: Duplicate `Pay_Head_ID` entries exist.
- **Cancellation Integrity**: `Receipt.DOCancel` is NULL, relying on `Dormant` (-1, -2) which has unclear precise semantics between 'cancelled', 'reversed', and 'superseded'.
- **Date Anomalies**: Legacy uses OADate (float), some fields like `RecDate` may have `-1` sentinels or other bad floats.
