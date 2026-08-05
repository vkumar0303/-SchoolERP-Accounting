using System;

namespace SchoolERP.Application.Accounting.Commands;

public class PostVoucherCommand
{
    public Guid VoucherId { get; set; }
    public string UserId { get; set; } = string.Empty;
}
