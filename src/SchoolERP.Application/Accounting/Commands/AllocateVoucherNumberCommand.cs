using System;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Commands;

public class AllocateVoucherNumberCommand
{
    public Guid OrganizationId { get; init; }
    public Guid FinancialYearId { get; init; }
    public VoucherType VoucherType { get; init; }
}
