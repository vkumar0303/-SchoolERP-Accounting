import pyodbc
import json
import datetime
from decimal import Decimal

def get_connection():
    try:
        return pyodbc.connect('Driver={ODBC Driver 17 for SQL Server};Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=yes;')
    except Exception:
        return pyodbc.connect('Driver={SQL Server};Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=yes;')

conn = get_connection()
cursor = conn.cursor()

def run_query(sql, fetch=True):
    try:
        cursor.execute(sql)
        if fetch and cursor.description:
            columns = [column[0] for column in cursor.description]
            results = []
            for row in cursor.fetchall():
                row_dict = {}
                for i, value in enumerate(row):
                    if isinstance(value, Decimal):
                        row_dict[columns[i]] = float(value)
                    else:
                        row_dict[columns[i]] = value
                results.append(row_dict)
            return results
        return []
    except Exception as e:
        return [{"error": str(e)}]

def oadate_to_datetime(oadate):
    if oadate is None: return None
    try:
        f = float(oadate)
        if f <= 0: return None
        # OADate epoch is Dec 30, 1899
        dt = datetime.datetime(1899, 12, 30) + datetime.timedelta(days=f)
        return dt.strftime('%Y-%m-%d')
    except:
        return None

# --- 1. Receipt to ReceiptDtls Relationship ---
print("1. Receipt Relationship")
rel_tests = []

def test_rel(name, r_keys, rd_keys):
    join_cond = " AND ".join([f"r.{rk} = rd.{dk}" for rk, dk in zip(r_keys, rd_keys)])
    r_group = ", ".join([f"r.{k}" for k in r_keys])
    rd_group = ", ".join([f"rd.{k}" for k in rd_keys])
    
    r_count = run_query("SELECT COUNT(*) as c FROM Receipt")[0]['c']
    rd_count = run_query("SELECT COUNT(*) as c FROM ReceiptDtls")[0]['c']
    
    r_matched = run_query(f"SELECT COUNT(*) as c FROM (SELECT DISTINCT {r_group} FROM Receipt r JOIN ReceiptDtls rd ON {join_cond}) t")[0]['c']
    
    rd_matched = run_query(f"SELECT COUNT(*) as c FROM Receipt r JOIN ReceiptDtls rd ON {join_cond}")[0]['c']
    rd_orphan = run_query(f"SELECT COUNT(*) as c FROM ReceiptDtls rd LEFT JOIN Receipt r ON {join_cond} WHERE r.RecNo IS NULL")[0]['c']
    
    multi_r = run_query(f"SELECT COUNT(*) as c FROM (SELECT {rd_group} FROM ReceiptDtls rd GROUP BY {rd_group} HAVING COUNT(DISTINCT rd.AutoID) > 1) t")[0]['c']
    
    # Are we multiplying ReceiptDtls?
    multiplication = rd_matched - (rd_count - rd_orphan)
    
    return {
        "Name": name,
        "Receipt Headers Matched": r_matched,
        "Receipt Headers Unmatched": r_count - r_matched,
        "ReceiptDtls Matched": rd_count - rd_orphan,
        "ReceiptDtls Orphan": rd_orphan,
        "Multiplication (M:N collision)": multiplication,
        "Coverage %": round(((rd_count - rd_orphan) / rd_count) * 100, 2) if rd_count > 0 else 0
    }

rel_tests.append(test_rel("A: RecNo", ["RecNo"], ["RecNo"]))
rel_tests.append(test_rel("B: RecNo, UniReg", ["RecNo", "UniReg"], ["RecNo", "UniReg"]))
rel_tests.append(test_rel("C: RecNo, UniReg, AcaSession", ["RecNo", "UniReg", "AcaSession"], ["RecNo", "UniReg", "AcaSession"]))
rel_tests.append(test_rel("D: RecNo, UniReg, FeeDate", ["RecNo", "UniReg", "FeeDate"], ["RecNo", "UniReg", "FeeDate"]))
rel_tests.append(test_rel("E: GUID", ["GUID"], ["GUID"]))

# Best is C or D. Let's assume C (RecNo, UniReg, AcaSession) is robust. 
# We'll see from the output. Let's run a reconciliation on RecNo, UniReg, AcaSession.
print("2. Reconciliation")
recon = run_query("""
    SELECT 
        r.RecNo, r.UniReg, r.AcaSession, r.AmountPaid, r.AmountPayable, 
        SUM(rd.Amount) as SumAmount
    FROM Receipt r
    JOIN ReceiptDtls rd ON r.RecNo = rd.RecNo AND r.UniReg = rd.UniReg AND r.AcaSession = rd.AcaSession
    GROUP BY r.RecNo, r.UniReg, r.AcaSession, r.AmountPaid, r.AmountPayable
""")

exact_matches = sum(1 for x in recon if x['AmountPaid'] == x['SumAmount'])
mismatches = [x for x in recon if x['AmountPaid'] != x['SumAmount']]
total_mismatch_val = sum(abs((x['AmountPaid'] or 0) - (x['SumAmount'] or 0)) for x in mismatches)
pos_diff = sum(1 for x in mismatches if (x['AmountPaid'] or 0) > (x['SumAmount'] or 0))
neg_diff = sum(1 for x in mismatches if (x['AmountPaid'] or 0) < (x['SumAmount'] or 0))
payable_exact = sum(1 for x in recon if x['AmountPayable'] == x['SumAmount'])

# --- 3. Cancellation / Status Analysis ---
print("3. Status")
r_dormant = run_query("SELECT Dormant, COUNT(*) as c FROM Receipt GROUP BY Dormant")
rd_dormant = run_query("SELECT Dormant, COUNT(*) as c FROM ReceiptDtls GROUP BY Dormant")
docancel = run_query("SELECT DOCancel, COUNT(*) as c FROM Receipt GROUP BY DOCancel")
txstatus = run_query("SELECT TxStatus, COUNT(*) as c FROM Receipt GROUP BY TxStatus")

# Check overlap of dormant values
dormant_sample = run_query("SELECT TOP 5 RecNo, AmountPaid, Dormant, FeeDate FROM Receipt WHERE Dormant = -1 OR Dormant = -2")

# --- 4. Revalidate Accounts ---
print("4. Accounts")
acc_types = run_query("SELECT Acc_Type, COUNT(*) as c FROM Accounts GROUP BY Acc_Type")
acc_count = run_query("SELECT COUNT(*) as c FROM Accounts")[0]['c']
acc_distinct = run_query("SELECT COUNT(DISTINCT Acc_ID) as c FROM Accounts")[0]['c']
acc_dups = run_query("SELECT Acc_ID, COUNT(*) as c FROM Accounts GROUP BY Acc_ID HAVING COUNT(*) > 1")
acc_dup_sample = run_query("SELECT TOP 10 Acc_ID, Acc_Name, Dormant, ModTime FROM Accounts WHERE Acc_ID IN (SELECT Acc_ID FROM Accounts GROUP BY Acc_ID HAVING COUNT(*) > 1) ORDER BY Acc_ID, ModTime")

pay_acc_join = run_query("SELECT COUNT(*) as c FROM Payments p JOIN Accounts a ON p.Acc_ID = a.Acc_ID")[0]['c']
pay_count = run_query("SELECT COUNT(*) as c FROM Payments")[0]['c']

# --- 5. Pay Head ---
print("5. Pay Heads")
ph_count = run_query("SELECT COUNT(*) as c FROM Pay_Head")[0]['c']
ph_distinct = run_query("SELECT COUNT(DISTINCT Pay_Head_ID) as c FROM Pay_Head")[0]['c']
ph_dups = run_query("SELECT Pay_Head_ID, Pay_Head_Name, COUNT(*) as c FROM Pay_Head GROUP BY Pay_Head_ID, Pay_Head_Name HAVING COUNT(*) > 1")
ph_dup_sample = run_query("SELECT TOP 5 Pay_Head_ID, Pay_Head_Name, Dormant FROM Pay_Head WHERE Pay_Head_ID IN (SELECT Pay_Head_ID FROM Pay_Head GROUP BY Pay_Head_ID HAVING COUNT(*) > 1)")

# --- 6. Academic Session ---
print("6. AcaSession")
sessions = run_query("SELECT SessionName, SessionStartDate, SessionEndDate FROM AcaSession")
session_dates = []
for s in sessions:
    start_dt = oadate_to_datetime(s.get('SessionStartDate'))
    end_dt = oadate_to_datetime(s.get('SessionEndDate'))
    session_dates.append({"Session": s.get('SessionName'), "Start": start_dt, "End": end_dt})

# --- 7. OADate Conversion ---
print("7. OADates")
test_dates = [43331, 43556, 43738, 45658, 45705, 46082, -1]
date_conv = [{"OADate": d, "Date": oadate_to_datetime(d)} for d in test_dates]

# --- 8. Double-Entry ---
print("8. Double Entry")
de_query = """
SELECT TABLE_NAME, COLUMN_NAME 
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE COLUMN_NAME IN ('Debit', 'Credit', 'DebitAmount', 'CreditAmount', 'DrAmount', 'CrAmount', 'Journal', 'JournalEntry', 'Voucher', 'Ledger', 'LedgerAccount', 'TrialBalance', 'OpeningBalance', 'ClosingBalance', 'Contra')
"""
de_res = run_query(de_query)

# Output results to dict
results = {
    "rel_tests": rel_tests,
    "recon": {
        "total": len(recon),
        "exact": exact_matches,
        "mismatches": len(mismatches),
        "total_mismatch_val": total_mismatch_val,
        "pos_diff": pos_diff,
        "neg_diff": neg_diff,
        "payable_exact": payable_exact,
        "samples": mismatches[:5]
    },
    "status": {
        "r_dormant": r_dormant,
        "rd_dormant": rd_dormant,
        "docancel": docancel,
        "txstatus": txstatus,
        "dormant_sample": dormant_sample
    },
    "accounts": {
        "count": acc_count,
        "distinct": acc_distinct,
        "dups": acc_dups,
        "dup_sample": acc_dup_sample,
        "types": acc_types,
        "pay_count": pay_count,
        "pay_acc_join": pay_acc_join
    },
    "pay_head": {
        "count": ph_count,
        "distinct": ph_distinct,
        "dups": ph_dups,
        "dup_sample": ph_dup_sample
    },
    "sessions": session_dates,
    "dates": date_conv,
    "double_entry": de_res
}

with open('profiler_v2_results.json', 'w') as f:
    json.dump(results, f, indent=2)

print("Done")
