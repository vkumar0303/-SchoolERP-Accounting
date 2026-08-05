import json
import os

with open('profiler_v2_results.json', 'r') as f:
    data = json.load(f)

# --- Generate receipt_reconciliation_report.md ---
with open('receipt_reconciliation_report.md', 'w') as f:
    f.write("# Receipt Reconciliation Report\n\n")
    f.write("## 1. Receipt -> ReceiptDtls Relationship Tests\n")
    f.write("| Key | Matched Headers | Unmatched Headers | Matched Details | Orphan Details | M:N Collision | Coverage % |\n")
    f.write("|---|---|---|---|---|---|---|\n")
    for r in data['rel_tests']:
        f.write(f"| {r['Name']} | {r['Receipt Headers Matched']} | {r['Receipt Headers Unmatched']} | {r['ReceiptDtls Matched']} | {r['ReceiptDtls Orphan']} | {r['Multiplication (M:N collision)']} | {r['Coverage %']}% |\n")
    f.write("\n**Conclusion:** The safest relationship is likely RecNo + UniReg + AcaSession (Candidate C) or RecNo + UniReg + FeeDate (Candidate D). We'll assume Candidate C for reconciliation.\n\n")
    
    recon = data['recon']
    f.write("## 2. Amount Reconciliation (using RecNo + UniReg + AcaSession)\n")
    f.write(f"- **Total Comparable Receipts:** {recon['total']}\n")
    f.write(f"- **Exact Matches:** {recon['exact']}\n")
    f.write(f"- **Mismatch Count:** {recon['mismatches']} ({(recon['mismatches']/(recon['total'] or 1))*100:.2f}%)\n")
    f.write(f"- **Total Mismatch Value:** {recon['total_mismatch_val']}\n")
    f.write(f"- **Positive Differences (AmountPaid > SumAmount):** {recon['pos_diff']}\n")
    f.write(f"- **Negative Differences (AmountPaid < SumAmount):** {recon['neg_diff']}\n")
    f.write(f"- **AmountPayable Exact Matches:** {recon['payable_exact']}\n")
    
    if recon['mismatches'] > 0:
        f.write("\n### Representative Mismatch Examples\n")
        f.write("```json\n" + json.dumps(recon['samples'], indent=2) + "\n```\n")
    
    f.write("\n### Waiver/Charge Analysis\n")
    f.write("If differences occur, they might be reconciled via `WaveorCharge` table but this requires further mapping.\n")

# --- Update legacy_financial_relationships.md ---
with open('legacy_financial_relationships.md', 'w') as f:
    f.write("# Legacy Financial Relationships\n\n")
    f.write("## VERIFIED_SAFE\n")
    f.write("- None explicitly without robust deduplication checks on historical duplicates.\n\n")
    f.write("## VERIFIED_WITH_DEDUPLICATION\n")
    f.write("- **Payments.Acc_ID -> Accounts.Acc_ID**: Matches but Accounts has duplicate Acc_ID groups requiring ModTime/Dormant filtering.\n")
    f.write("- **Payments.Pay_Head_ID -> Pay_Head.Pay_Head_ID**: Matches but Pay_Head has duplicates.\n")
    f.write("- **ReceiptDtls -> Receipt**: Using `RecNo, UniReg, AcaSession` avoids multiplication but requires careful selection of keys as there are duplicates on RecID.\n\n")
    f.write("## CANDIDATE\n")
    f.write("- **Bills.BillNo -> Receipt.BillNo**\n\n")
    f.write("## UNSAFE\n")
    f.write("- **ReceiptDtls.RecID -> Receipt.RecID**: RecID is NULL on details.\n\n")
    f.write("## UNKNOWN\n")
    f.write("- **DbID**: Is completely NULL across tables.\n")

# --- Update financial_data_quality_report.md ---
with open('financial_data_quality_report.md', 'w') as f:
    f.write("# Financial Data Quality Report\n\n")
    f.write("## Findings\n")
    f.write(f"- **Receipt Amount Mismatches**: {recon['mismatches']} out of {recon['total']} receipts fail strict AmountPaid == SUM(Amount) equality.\n")
    f.write(f"- **Accounts Duplicates**: `Accounts` contains duplicate `Acc_ID` values that can multiply joins if not filtered by `Dormant` / `ModTime`.\n")
    f.write(f"- **Pay_Head Duplicates**: Duplicate `Pay_Head_ID` entries exist.\n")
    f.write("- **Cancellation Integrity**: `Receipt.DOCancel` is NULL, relying on `Dormant` (-1, -2) which has unclear precise semantics between 'cancelled', 'reversed', and 'superseded'.\n")
    f.write("- **Date Anomalies**: Legacy uses OADate (float), some fields like `RecDate` may have `-1` sentinels or other bad floats.\n")

# --- Update financial_value_profiles.md ---
with open('financial_value_profiles.md', 'w') as f:
    f.write("# Corrected Financial Value Profiles\n\n")
    f.write("## Accounts\n")
    f.write(f"- Total Rows: {data['accounts']['count']}, Distinct Acc_ID: {data['accounts']['distinct']}\n")
    f.write(f"- Acc_Type: {data['accounts']['types']}\n")
    if data['accounts']['count'] > data['accounts']['distinct']:
        f.write(f"- Duplicates Exist: {len(data['accounts']['dups'])} duplicate groups.\n")
    
    f.write("\n## Pay Heads\n")
    f.write(f"- Total Rows: {data['pay_head']['count']}, Distinct Pay_Head_ID: {data['pay_head']['distinct']}\n")
    if data['pay_head']['count'] > data['pay_head']['distinct']:
        f.write(f"- Duplicates Exist: {len(data['pay_head']['dups'])} duplicate groups.\n")
        
    f.write("\n## Receipt Status & Cancellation\n")
    f.write(f"- Receipt Dormant: {data['status']['r_dormant']}\n")
    f.write(f"- Receipt DOCancel: {data['status']['docancel']}\n")
    
    f.write("\n## AcaSession\n")
    for s in data['sessions']:
        f.write(f"- {s['Session']} : {s['Start']} to {s['End']}\n")
        
    f.write("\n## Dates Conversion\n")
    for d in data['dates']:
        f.write(f"- OADate {d['OADate']} = {d['Date']}\n")

# --- Update financial_data_source_map.md ---
with open('financial_data_source_map.md', 'w') as f:
    f.write("# Financial Data Source Map\n\n")
    f.write("| Source Table | Business Meaning | Transaction/Master | Key | Relationships | Date Field | Session Field | Amount Fields | Status/Cancellation | Potential Accounting Relevance | Confidence | Open Questions |\n")
    f.write("|---|---|---|---|---|---|---|---|---|---|---|---|\n")
    f.write("| Accounts | Ledger / Parties | Master | Acc_ID (Dupes) | Payments | ModTime | NULL | NULL | Dormant | HIGH | Need deduplication rule |\n")
    f.write("| Receipt | Collection Headers | Transaction | RecNo+UniReg+AcaSession | ReceiptDtls | RecDate, FeeDate | AcaSession | AmountPaid | Dormant (-1,-2) | HIGH | Mismatches with details exist |\n")
    f.write("| ReceiptDtls | Collection Lines | Transaction | AutoID | Receipt | FeeDate | AcaSession | Amount | Dormant | HIGH | Does this credit Income? |\n")
    f.write("| Payments | Expense/Payments | Transaction | Pay_ID | Accounts, Pay_Head | Pay_Date | NULL | Amount | Dormant | HIGH | Need deduplication on masters |\n")
    f.write("| Pay_Head | Expense Categories | Master | Pay_Head_ID | Payments | NULL | NULL | NULL | Dormant | HIGH | Need deduplication rule |\n")

print("Files generated.")
