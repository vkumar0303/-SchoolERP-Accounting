using SchoolERP.Domain.Accounting;
using System;

namespace SchoolERP.Application.Accounting;

public static class VoucherNumberFormatter
{
    public static string GetPrefix(VoucherType voucherType)
    {
        return voucherType switch
        {
            VoucherType.Receipt => "REC",
            VoucherType.Payment => "PAY",
            VoucherType.Contra => "CON",
            VoucherType.Journal => "JV",
            VoucherType.Purchase => "PUR",
            VoucherType.Income => "INC",
            VoucherType.DebitNote => "DN",
            VoucherType.CreditNote => "CN",
            VoucherType.OpeningBalance => "OB",
            _ => throw new ArgumentOutOfRangeException(nameof(voucherType), $"No prefix mapped for VoucherType: {voucherType}")
        };
    }

    public static string Format(VoucherType voucherType, string financialYearName, int number)
    {
        if (string.IsNullOrWhiteSpace(financialYearName))
            throw new ArgumentException("Financial year name cannot be empty.", nameof(financialYearName));

        if (number <= 0 || number > 999999)
            throw new ArgumentOutOfRangeException(nameof(number), "Allocated number must be between 1 and 999999.");

        string prefix = GetPrefix(voucherType);
        return $"{prefix}/{financialYearName}/{number:000000}";
    }
}
