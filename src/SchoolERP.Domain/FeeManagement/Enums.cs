namespace SchoolERP.Domain.FeeManagement;

public enum FeeDemandStatus
{
    Draft,
    Generated,
    PartiallyPaid,
    Paid,
    Cancelled,
    Voided
}

public enum AssignmentStatus
{
    Draft,
    Active,
    Frozen,
    Completed,
    Superseded,
    Cancelled
}

public enum ReceiptStatus
{
    Initiated,
    Pending,
    Successful,
    Posted,
    Failed,
    Reversed
}

public enum PaymentMode
{
    Cash,
    Cheque,
    UPI,
    Card,
    BankTransfer
}

public enum AdjustmentType
{
    Concession,
    Scholarship,
    LateFee,
    Fine,
    ManualAdjustment
}

public enum AcademicSessionStatus
{
    Draft,
    Active,
    Closed,
    Archived
}

public enum FeeStructureStatus
{
    Draft,
    Active,
    Superseded
}

