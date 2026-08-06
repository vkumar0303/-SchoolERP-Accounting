using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeReceipt : Entity
{
    public string ReceiptNumber { get; private set; }
    public DateOnly ReceiptDate { get; private set; }

    protected FeeReceipt() { }

    internal FeeReceipt(string receiptNumber, DateOnly receiptDate)
    {
        if (string.IsNullOrWhiteSpace(receiptNumber)) throw new DomainException("ReceiptNumber cannot be blank.");

        ReceiptNumber = receiptNumber.Trim();
        ReceiptDate = receiptDate;
    }
}
