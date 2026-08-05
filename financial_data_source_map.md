# Financial Data Source Map

| Source Table | Business Meaning | Transaction/Master | Key | Relationships | Date Field | Session Field | Amount Fields | Status/Cancellation | Potential Accounting Relevance | Confidence | Open Questions |
|---|---|---|---|---|---|---|---|---|---|---|---|
| Accounts | Ledger / Parties | Master | Acc_ID (Dupes) | Payments | ModTime | NULL | NULL | Dormant | HIGH | Need deduplication rule |
| Receipt | Collection Headers | Transaction | RecNo+UniReg+AcaSession | ReceiptDtls | RecDate, FeeDate | AcaSession | AmountPaid | Dormant (-1,-2) | HIGH | Mismatches with details exist |
| ReceiptDtls | Collection Lines | Transaction | AutoID | Receipt | FeeDate | AcaSession | Amount | Dormant | HIGH | Does this credit Income? |
| Payments | Expense/Payments | Transaction | Pay_ID | Accounts, Pay_Head | Pay_Date | NULL | Amount | Dormant | HIGH | Need deduplication on masters |
| Pay_Head | Expense Categories | Master | Pay_Head_ID | Payments | NULL | NULL | NULL | Dormant | HIGH | Need deduplication rule |
