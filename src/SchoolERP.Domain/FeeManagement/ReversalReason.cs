using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public record ReversalReason
{
    public string Code { get; init; }
    public string Description { get; init; }

    public ReversalReason(string code, string description)
    {
        Code = code;
        Description = description;
    }

    public static readonly ReversalReason DuplicatePayment = new("DUP", "Duplicate Payment");
    public static readonly ReversalReason WrongAmount = new("AMT", "Wrong Amount");
    public static readonly ReversalReason WrongStudent = new("STU", "Wrong Student");
    public static readonly ReversalReason CancellationRequest = new("CXL", "Cancellation Request");
    public static readonly ReversalReason SystemError = new("SYS", "System Error");

    public static ReversalReason Custom(string code, string description) => new(code, description);
}
