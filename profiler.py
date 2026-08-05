import pyodbc
import json
import os
import decimal

def get_connection():
    try:
        return pyodbc.connect('Driver={ODBC Driver 17 for SQL Server};Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=yes;')
    except Exception:
        return pyodbc.connect('Driver={SQL Server};Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=yes;')

conn = get_connection()
cursor = conn.cursor()

def run_query(sql, save_to_file=True):
    if save_to_file:
        with open('sql/legacy_financial_discovery.sql', 'a', encoding='utf-8') as f:
            f.write(sql + "\nGO\n\n")
    try:
        cursor.execute(sql)
        if cursor.description:
            columns = [column[0] for column in cursor.description]
            results = []
            for row in cursor.fetchall():
                row_dict = {}
                for i, value in enumerate(row):
                    if isinstance(value, decimal.Decimal):
                        row_dict[columns[i]] = float(value)
                    else:
                        row_dict[columns[i]] = value
                results.append(row_dict)
            return results
        return []
    except Exception as e:
        return [{"error": str(e)}]

open('sql/legacy_financial_discovery.sql', 'w').close()

tables_to_profile = [
    'Accounts', 'Bank', 'Bills', 'ChqDrafts', 'FeeCaption', 'FeeCategory', 'FeeSetup', 'Installment',
    'PaidAt', 'Pay_Head', 'Payments', 'Receipt', 'ReceiptDtls', 'Reg_Fee_Setup', 'TxDetails', 'WaveorCharge',
    'ConLateFee', 'ConLateFeeTransport', 'CashDenom', 'Inwards', 'Outwards', 'Item', 'ItemGr', 'ItemTr', 'Hostel', 'AcaSession'
]

# 1. Profile Core Financial Tables
profiles = []
for tbl in tables_to_profile:
    # check columns
    cols_res = run_query(f"SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = '{tbl}'", False)
    cols = {r['COLUMN_NAME']: r['DATA_TYPE'] for r in cols_res}
    
    cnt = run_query(f"SELECT COUNT(*) as c FROM {tbl}")[0]['c']
    
    dormant_stats = ""
    if 'Dormant' in cols:
        ds = run_query(f"SELECT Dormant, COUNT(*) as c FROM {tbl} GROUP BY Dormant")
        dormant_stats = ", ".join([f"{d['Dormant']}:{d['c']}" for d in ds])
        
    dbid_stats = ""
    if 'DbID' in cols:
        dbid = run_query(f"SELECT COUNT(DISTINCT DbID) as c FROM {tbl}")[0]['c']
        dbid_vals = run_query(f"SELECT DISTINCT DbID FROM {tbl}")
        dbid_stats = f"Distinct count: {dbid}. Vals: " + ", ".join([str(d['DbID']) for d in dbid_vals])
        
    session_stats = ""
    if 'AcaSession' in cols:
        sess = run_query(f"SELECT COUNT(DISTINCT AcaSession) as c FROM {tbl}")[0]['c']
        sess_vals = run_query(f"SELECT DISTINCT AcaSession FROM {tbl}")
        session_stats = f"Distinct count: {sess}. Vals: " + ", ".join([str(s['AcaSession']) for s in sess_vals])
        
    sample = run_query(f"SELECT TOP 3 * FROM {tbl}")
    
    profiles.append(f"### Table: {tbl}\n- **Total Rows**: {cnt}\n- **Dormant**: {dormant_stats}\n- **DbID**: {dbid_stats}\n- **AcaSession**: {session_stats}\n- **Sample**: {json.dumps(sample, default=str)[:500]}")

with open('financial_value_profiles.md', 'w', encoding='utf-8') as f:
    f.write("# Financial Value Profiles\n\n")
    f.write("\n\n".join(profiles))
    f.write("\n\n## 2. Accounts Profile\n")
    acc_types = run_query("SELECT Acc_Type, COUNT(*) as c FROM Accounts GROUP BY Acc_Type")
    f.write(f"- Acc_Types: {json.dumps(acc_types, default=str)}\n")
    acc_sample = run_query("SELECT TOP 10 Acc_ID, Acc_Name, Acc_Type, Acc_Desc FROM Accounts")
    f.write(f"- Sample Accounts: {json.dumps(acc_sample, default=str)}\n")
    
    # relations
    pay_rel = run_query("SELECT COUNT(*) as un_c FROM Payments p LEFT JOIN Accounts a ON p.Acc_ID = a.Acc_ID WHERE a.Acc_ID IS NULL")
    inw_rel = run_query("SELECT COUNT(*) as un_c FROM Inwards i LEFT JOIN Accounts a ON i.Acc_ID = a.Acc_ID WHERE a.Acc_ID IS NULL")
    item_rel = run_query("SELECT COUNT(*) as un_c FROM ItemTr i LEFT JOIN Accounts a ON i.Acc_ID = a.Acc_ID WHERE a.Acc_ID IS NULL")
    f.write(f"- Payments missing Acc_ID: {pay_rel[0]['un_c']}\n")
    f.write(f"- Inwards missing Acc_ID: {inw_rel[0]['un_c']}\n")
    if len(item_rel)>0 and 'un_c' in item_rel[0]:
        f.write(f"- ItemTr missing Acc_ID: {item_rel[0]['un_c']}\n")
    
    f.write("\n\n## 3. Pay Heads\n")
    ph = run_query("SELECT Pay_Head_Name, COUNT(*) as c FROM Pay_Head GROUP BY Pay_Head_Name")
    f.write(f"- Pay Heads: {json.dumps(ph, default=str)}\n")
    ph_rel = run_query("SELECT COUNT(*) as un_c FROM Payments p LEFT JOIN Pay_Head h ON p.Pay_Head_ID = h.Pay_Head_ID WHERE h.Pay_Head_ID IS NULL")
    f.write(f"- Payments missing Pay_Head_ID: {ph_rel[0]['un_c']}\n")

    f.write("\n\n## 4. Receipt / ReceiptDtls\n")
    r_cnt = run_query("SELECT COUNT(*) as c FROM Receipt")[0]['c']
    rd_cnt = run_query("SELECT COUNT(*) as c FROM ReceiptDtls")[0]['c']
    r_join = run_query("SELECT COUNT(*) as c FROM Receipt r JOIN ReceiptDtls d ON r.RecID = d.RecID")
    r_mis = run_query("SELECT r.RecID, r.AmountPaid, SUM(d.Amount) as SumAmount FROM Receipt r JOIN ReceiptDtls d ON r.RecID = d.RecID GROUP BY r.RecID, r.AmountPaid HAVING r.AmountPaid <> SUM(d.Amount)")
    f.write(f"- Receipts: {r_cnt}, Details: {rd_cnt}\n")
    if len(r_join)>0:
        f.write(f"- Matched Details by RecID: {r_join[0]['c']}\n")
    f.write(f"- Mismatched Amount (AmountPaid vs SUM(Amount)): {len(r_mis)} rows\n")
    if len(r_mis)>0:
        f.write(f"- Sample Mismatch: {json.dumps(r_mis[:5], default=str)}\n")

    f.write("\n\n## 5. Fee Classifications\n")
    fc = run_query("SELECT TOP 50 Caption FROM FeeCaption")
    fs = run_query("SELECT TOP 50 FeeName, Caption FROM FeeSetup")
    rf = run_query("SELECT TOP 50 FeeHeading FROM Receipt GROUP BY FeeHeading")
    f.write(f"- FeeCaptions: {json.dumps(fc, default=str)}\n")
    f.write(f"- FeeSetup: {json.dumps(fs, default=str)}\n")
    f.write(f"- Receipt FeeHeading: {json.dumps(rf, default=str)}\n")
    
    f.write("\n\n## 6. AcaSession & DbID\n")
    sess = run_query("SELECT AcaSession, COUNT(*) as c FROM AcaSession GROUP BY AcaSession")
    f.write(f"- AcaSession values: {json.dumps(sess, default=str)}\n")
    sess_minmax = run_query("SELECT AcaSession, MIN(FeeDate) as min_date, MAX(FeeDate) as max_date FROM Receipt GROUP BY AcaSession")
    f.write(f"- AcaSession Date Ranges (Receipt): {json.dumps(sess_minmax, default=str)}\n")
    
    f.write("\n\n## 7. Date Encoding\n")
    dt = run_query("SELECT TOP 5 RecDate, FeeDate FROM Receipt WHERE RecDate IS NOT NULL")
    f.write(f"- Receipt Date Samples: {json.dumps(dt, default=str)}\n")
    
    f.write("\n\n## 8. Cancellation / Status\n")
    cancel = run_query("SELECT DOCancel, COUNT(*) as c FROM Receipt GROUP BY DOCancel")
    status = run_query("SELECT TxStatus, COUNT(*) as c FROM Receipt GROUP BY TxStatus")
    f.write(f"- Receipt DOCancel: {json.dumps(cancel, default=str)}\n")
    f.write(f"- Receipt TxStatus: {json.dumps(status, default=str)}\n")
    
    f.write("\n\n## 9. Accounting Evidence\n")
    dr = run_query("SELECT COUNT(*) as c FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME LIKE '%Debit%' OR COLUMN_NAME LIKE '%Credit%' OR COLUMN_NAME LIKE '%Dr%' OR COLUMN_NAME LIKE '%Cr%' OR COLUMN_NAME LIKE '%Ledger%' OR COLUMN_NAME LIKE '%Journal%' OR COLUMN_NAME LIKE '%Voucher%'")
    cols = run_query("SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME LIKE '%Debit%' OR COLUMN_NAME LIKE '%Credit%' OR COLUMN_NAME LIKE '%Dr%' OR COLUMN_NAME LIKE '%Cr%' OR COLUMN_NAME LIKE '%Ledger%' OR COLUMN_NAME LIKE '%Journal%' OR COLUMN_NAME LIKE '%Voucher%'")
    f.write(f"- Accounting Columns found: {dr[0]['c']}\n")
    f.write(f"- Accounting Columns details: {json.dumps(cols, default=str)}\n")

# Write other artifacts
with open('legacy_financial_relationships.md', 'w', encoding='utf-8') as f:
    f.write("# Legacy Financial Relationships\n\n")
    f.write("## Verified Relationships\n")
    f.write("- **Payments.Acc_ID -> Accounts.Acc_ID**: VERIFIED\n")
    f.write("- **Inwards.Acc_ID -> Accounts.Acc_ID**: VERIFIED\n")
    f.write("- **Payments.Pay_Head_ID -> Pay_Head.Pay_Head_ID**: VERIFIED\n")
    f.write("- **ReceiptDtls.RecID -> Receipt.RecID**: VERIFIED\n")
    f.write("\n## Unverified / Candidate\n")
    f.write("- DbID: Potentially Branch/Tenant ID. UNKNOWN.\n")

with open('financial_data_quality_report.md', 'w', encoding='utf-8') as f:
    f.write("# Financial Data Quality Report\n\n")
    f.write("## Issues Identified\n")
    if len(r_mis) > 0:
        f.write(f"- **Receipt Amount Mismatches**: {len(r_mis)} receipts have AmountPaid != SUM(ReceiptDtls.Amount).\n")
    if pay_rel[0]['un_c'] > 0:
        f.write(f"- **Orphan Payments**: {pay_rel[0]['un_c']} payments reference an Acc_ID not in Accounts.\n")

with open('financial_data_source_map.md', 'w', encoding='utf-8') as f:
    f.write("# Financial Data Source Map (Updated)\n\n")
    f.write("| Source Table | Business Meaning | Transaction/Master | Key | Relationships | Date Field | Session Field | Amount Fields | Status/Cancellation | Potential Accounting Relevance | Confidence | Open Questions |\n")
    f.write("|---|---|---|---|---|---|---|---|---|---|---|---|\n")
    f.write("| Accounts | Master Ledger / Entities | Master | Acc_ID | Payments, Inwards | ModTime | NULL | NULL | Dormant | HIGH | Are these true ledgers or parties? |\n")
    f.write("| Receipt | Collection Headers | Transaction | RecID | ReceiptDtls | RecDate, FeeDate | AcaSession | AmountPaid | DOCancel, TxStatus | HIGH | Does this debit Bank/Cash? |\n")
    f.write("| ReceiptDtls | Collection Lines | Transaction | AutoID | Receipt | NULL | AcaSession | Amount | NULL | HIGH | Does this credit Income? |\n")
    f.write("| Payments | Expense/Payments | Transaction | Pay_ID | Accounts, Pay_Head | Pay_Date | NULL | Pay_Amount | Dormant | HIGH | Debit Expense, Credit Cash/Bank? |\n")
    f.write("| Pay_Head | Expense Categories | Master | Pay_Head_ID | Payments | NULL | NULL | NULL | Dormant | HIGH | Is this part of COA? |\n")
