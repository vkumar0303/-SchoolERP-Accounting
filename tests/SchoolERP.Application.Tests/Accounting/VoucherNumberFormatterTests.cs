using System;
using SchoolERP.Application.Accounting;
using SchoolERP.Domain.Accounting;
using Xunit;

namespace SchoolERP.Application.Tests.Accounting;

public class VoucherNumberFormatterTests
{
    [Fact]
    public void GetPrefix_ReturnsCorrectPrefixForValidVoucherType()
    {
        Assert.Equal("REC", VoucherNumberFormatter.GetPrefix(VoucherType.Receipt));
        Assert.Equal("PAY", VoucherNumberFormatter.GetPrefix(VoucherType.Payment));
        Assert.Equal("JV", VoucherNumberFormatter.GetPrefix(VoucherType.Journal));
        Assert.Equal("CON", VoucherNumberFormatter.GetPrefix(VoucherType.Contra));
    }

    [Fact]
    public void Format_ReturnsExpectedString()
    {
        string result = VoucherNumberFormatter.Format(VoucherType.Receipt, "2026-27", 1);
        Assert.Equal("REC/2026-27/000001", result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1000000)]
    public void Format_ThrowsArgumentOutOfRangeException_ForInvalidNumber(int number)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => VoucherNumberFormatter.Format(VoucherType.Receipt, "2026-27", number));
    }
}
