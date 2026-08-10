using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Finance.Contracts;

public class AccountingPostingRequest
{
    public string SourceModule { get; set; } = string.Empty;
    public string SourceReference { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public Guid AcademicSessionId { get; set; }
    public Guid CorrelationId { get; set; }
    public List<PostingLine> Lines { get; set; } = new();
}

public class PostingLine
{
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; } // Signed amount
}
