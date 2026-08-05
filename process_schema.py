import csv

def categorize_table(table_name):
    finance = ['Accounts', 'Bank', 'Bills', 'ChqDrafts', 'FeeCaption', 'FeeCategory', 'FeeSetup', 'Installment', 'Payments', 'Receipt', 'ReceiptDtls', 'Reg_Fee_Setup', 'TxDetails', 'WaveorCharge', 'PaidAt', 'Pay_Head', 'ConLateFee', 'ConLateFeeTransport']
    student = ['Students', 'Students_temp', 'TcData', 'StdDoc', 'Enquiry', 'Attendance', 'AttendanceRegister']
    academic = ['Subjects', 'SubjectsRel', 'StdSub', 'ExamSub', 'ExamField', 'ExamTimetable', 'ConfigExam', 'Marks', 'HeadMarks', 'Heads', 'Test', 'TestSet', 'ReportCard', 'PublishReportCard', 'Activity', 'ActivityGroup', 'Syllabus', 'Homework']
    hr = ['Teacher', 'TeachUserRel', 'Substitution', 'LoginDetails', 'Roles', 'Permissions']
    transport = ['Route', 'Stops', 'Vehicle', 'Driver', 'VehicleonRt', 'DriverOnVehicle', 'Conveyance']
    infra = ['Hostel', 'GatePass', 'Item', 'ItemGr', 'ItemTr']
    misc = ['AcaSession', 'Setup', 'RoutineSetup', 'Misc']
    
    if table_name in finance: return 'Finance & Accounting'
    if table_name in student: return 'Student Management'
    if table_name in academic: return 'Academics & Exams'
    if table_name in hr: return 'HR & Admin'
    if table_name in transport: return 'Transport'
    if table_name in infra: return 'Infrastructure & Inventory'
    if table_name in misc: return 'Configuration & Setup'
    
    # Defaults
    if 'Fee' in table_name or 'Receipt' in table_name or 'Pay' in table_name or 'Bank' in table_name:
        return 'Finance & Accounting'
    
    return 'Other/Uncategorized'

schema_by_table = {}
with open('schema.csv', 'r', encoding='utf-8') as f:
    reader = csv.reader(f)
    for row in reader:
        if not row or len(row) < 3: continue
        table, col, dtype, maxlen = row[0], row[1], row[2], row[3] if len(row) > 3 else ''
        if table == 'TABLE_NAME': continue
        if table not in schema_by_table:
            schema_by_table[table] = []
        schema_by_table[table].append({'col': col, 'dtype': dtype, 'maxlen': maxlen})

with open('data_dictionary.md', 'w', encoding='utf-8') as f:
    f.write('# School ERP Data Dictionary\n\n')
    
    tables_by_module = {}
    for t in schema_by_table.keys():
        mod = categorize_table(t)
        if mod not in tables_by_module:
            tables_by_module[mod] = []
        tables_by_module[mod].append(t)
        
    for mod, tables in sorted(tables_by_module.items()):
        f.write(f'## Module: {mod}\n')
        for t in sorted(tables):
            f.write(f'### Table: {t}\n')
            f.write('| Column Name | Data Type | Max Length | Notes |\n')
            f.write('|---|---|---|---|\n')
            for c in schema_by_table[t]:
                f.write(f"| {c['col']} | {c['dtype']} | {c['maxlen']} | |\n")
            f.write('\n')

with open('financial_data_source_map.md', 'w', encoding='utf-8') as f:
    f.write('# Financial Data Source Map\n\n')
    f.write('## Financially Relevant Tables\n\n')
    f.write('| Source Table | Potential Accounting Event | Identified Keys & Relationships |\n')
    f.write('|---|---|---|\n')
    
    if 'Finance & Accounting' in tables_by_module:
        for t in tables_by_module['Finance & Accounting']:
            cols = [c['col'] for c in schema_by_table[t]]
            keys = [c for c in cols if 'id' in c.lower() or c.lower() == 'session']
            keys_str = ', '.join(keys)
            f.write(f'| {t} | To Be Analyzed | Keys: {keys_str} |\n')
