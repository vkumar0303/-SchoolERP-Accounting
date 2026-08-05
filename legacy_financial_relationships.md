# Legacy Financial Relationships

## VERIFIED_SAFE
- None explicitly without robust deduplication checks on historical duplicates.

## VERIFIED_WITH_DEDUPLICATION
- **Payments.Acc_ID -> Accounts.Acc_ID**: Matches but Accounts has duplicate Acc_ID groups requiring ModTime/Dormant filtering.
- **Payments.Pay_Head_ID -> Pay_Head.Pay_Head_ID**: Matches but Pay_Head has duplicates.
- **ReceiptDtls -> Receipt**: Using `RecNo, UniReg, AcaSession` avoids multiplication but requires careful selection of keys as there are duplicates on RecID.

## CANDIDATE
- **Bills.BillNo -> Receipt.BillNo**

## UNSAFE
- **ReceiptDtls.RecID -> Receipt.RecID**: RecID is NULL on details.

## UNKNOWN
- **DbID**: Is completely NULL across tables.
