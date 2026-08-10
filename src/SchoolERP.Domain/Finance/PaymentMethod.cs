using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Finance;

public abstract class PaymentMethod
{
    public decimal Amount { get; private set; }

    protected PaymentMethod(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Payment amount must be greater than zero.");
        Amount = amount;
    }

    public abstract void Validate();
}

public class CashPayment : PaymentMethod
{
    public CashPayment(decimal amount) : base(amount) { }

    public override void Validate()
    {
        // No specific validation for cash
    }
}

public class UPIPayment : PaymentMethod
{
    public string TransactionId { get; private set; }
    public string UPINumber { get; private set; }

    public UPIPayment(decimal amount, string transactionId, string upiNumber) : base(amount)
    {
        if (string.IsNullOrWhiteSpace(transactionId))
            throw new DomainException("UPI Transaction ID is required.");
        if (string.IsNullOrWhiteSpace(upiNumber))
            throw new DomainException("UPI Number is required.");

        TransactionId = transactionId;
        UPINumber = upiNumber;
    }

    public override void Validate()
    {
        // Add specific validation logic
    }
}

public class CardPayment : PaymentMethod
{
    public string CardNetwork { get; private set; }
    public string Last4Digits { get; private set; }
    public string TransactionId { get; private set; }

    public CardPayment(decimal amount, string cardNetwork, string last4Digits, string transactionId) : base(amount)
    {
        if (string.IsNullOrWhiteSpace(cardNetwork))
            throw new DomainException("Card Network is required.");
        if (string.IsNullOrWhiteSpace(last4Digits) || last4Digits.Length != 4)
            throw new DomainException("Last 4 digits must be 4 characters.");
        if (string.IsNullOrWhiteSpace(transactionId))
            throw new DomainException("Transaction ID is required.");

        CardNetwork = cardNetwork;
        Last4Digits = last4Digits;
        TransactionId = transactionId;
    }

    public override void Validate()
    {
    }
}

public class BankTransferPayment : PaymentMethod
{
    public string BankName { get; private set; }
    public string TransactionId { get; private set; }
    public DateOnly TransferDate { get; private set; }

    public BankTransferPayment(decimal amount, string bankName, string transactionId, DateOnly transferDate) : base(amount)
    {
        if (string.IsNullOrWhiteSpace(bankName))
            throw new DomainException("Bank name is required.");
        if (string.IsNullOrWhiteSpace(transactionId))
            throw new DomainException("Transaction ID is required.");

        BankName = bankName;
        TransactionId = transactionId;
        TransferDate = transferDate;
    }

    public override void Validate()
    {
    }
}

public class ChequePayment : PaymentMethod
{
    public string BankName { get; private set; }
    public string ChequeNumber { get; private set; }
    public DateOnly ChequeDate { get; private set; }

    public ChequePayment(decimal amount, string bankName, string chequeNumber, DateOnly chequeDate) : base(amount)
    {
        if (string.IsNullOrWhiteSpace(bankName))
            throw new DomainException("Bank name is required.");
        if (string.IsNullOrWhiteSpace(chequeNumber))
            throw new DomainException("Cheque number is required.");

        BankName = bankName;
        ChequeNumber = chequeNumber;
        ChequeDate = chequeDate;
    }

    public override void Validate()
    {
        if (ChequeDate > DateOnly.FromDateTime(DateTime.UtcNow).AddMonths(3))
            throw new DomainException("Cheque date cannot be more than 3 months in the future.");
    }
}
