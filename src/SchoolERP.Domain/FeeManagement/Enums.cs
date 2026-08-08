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

public enum SettlementStatus
{
    Draft,
    Validated,
    Allocated,
    Settled,
    PostingPending,
    Posted,
    Archived,
    Voided,
    Reversed
}

public enum SettlementType
{
    FeePayment,
    AdvancePayment,
    Adjustment,
    Refund,
    WriteOff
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

