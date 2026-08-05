# Receipt Reconciliation Report

## 1. Receipt -> ReceiptDtls Relationship Tests
| Key | Matched Headers | Unmatched Headers | Matched Details | Orphan Details | M:N Collision | Coverage % |
|---|---|---|---|---|---|---|
| A: RecNo | 17187 | 48304 | 276000 | 3528 | 1113344 | 98.74% |
| B: RecNo, UniReg | 63691 | 1800 | 275998 | 3530 | 1986 | 98.74% |
| C: RecNo, UniReg, AcaSession | 64291 | 1200 | 275998 | 3530 | 12 | 98.74% |
| D: RecNo, UniReg, FeeDate | 63226 | 2265 | 164688 | 114840 | 1532 | 58.92% |
| E: GUID | 0 | 65491 | 0 | 279528 | 0 | 0.0% |

**Conclusion:** The safest relationship is likely RecNo + UniReg + AcaSession (Candidate C) or RecNo + UniReg + FeeDate (Candidate D). We'll assume Candidate C for reconciliation.

## 2. Amount Reconciliation (using RecNo + UniReg + AcaSession)
- **Total Comparable Receipts:** 64292
- **Exact Matches:** 64247
- **Mismatch Count:** 45 (0.07%)
- **Total Mismatch Value:** 42430.0
- **Positive Differences (AmountPaid > SumAmount):** 5
- **Negative Differences (AmountPaid < SumAmount):** 40
- **AmountPayable Exact Matches:** 47949

### Representative Mismatch Examples
```json
[
  {
    "RecNo": 800391,
    "UniReg": 3798,
    "AcaSession": "2019-20",
    "AmountPaid": 1050.0,
    "AmountPayable": 1050.0,
    "SumAmount": 1350.0
  },
  {
    "RecNo": 800467,
    "UniReg": 3714,
    "AcaSession": "2019-20",
    "AmountPaid": 1200.0,
    "AmountPayable": 1200.0,
    "SumAmount": 1500.0
  },
  {
    "RecNo": 800468,
    "UniReg": 3713,
    "AcaSession": "2019-20",
    "AmountPaid": 1450.0,
    "AmountPayable": 1450.0,
    "SumAmount": 1750.0
  },
  {
    "RecNo": 800931,
    "UniReg": 4408,
    "AcaSession": "2021-22",
    "AmountPaid": 1440.0,
    "AmountPayable": 1440.0,
    "SumAmount": 2880.0
  },
  {
    "RecNo": 801017,
    "UniReg": 272,
    "AcaSession": "2019-20",
    "AmountPaid": 1200.0,
    "AmountPayable": 1200.0,
    "SumAmount": 1350.0
  }
]
```

### Waiver/Charge Analysis
If differences occur, they might be reconciled via `WaveorCharge` table but this requires further mapping.
