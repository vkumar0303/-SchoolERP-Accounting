using System;

namespace SchoolERP.Domain.Finance;

public abstract class PaymentMethod
{
    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; }

    protected PaymentMethod(decimal amount, DateTime paymentDate)
    {
        if (amount <= 0) throw new ArgumentException("Amount must be greater than zero");
        Amount = amount;
        PaymentDate = paymentDate;
    }

    public abstract string GetReference();
}

public class CashPayment : PaymentMethod
{
    public CashPayment(decimal amount, DateTime paymentDate) : base(amount, paymentDate) { }
    public override string GetReference() => "CASH";
}

public class UPIPayment : PaymentMethod
{
    public string TransactionId { get; private set; }
    public string Provider { get; private set; }

    public UPIPayment(decimal amount, DateTime paymentDate, string transactionId, string provider) : base(amount, paymentDate)
    {
        TransactionId = transactionId ?? throw new ArgumentNullException(nameof(transactionId));
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
    }

    public override string GetReference() => $"UPI-{TransactionId}";
}

public class BankTransferPayment : PaymentMethod
{
    public string ReferenceNumber { get; private set; }
    public string BankName { get; private set; }

    public BankTransferPayment(decimal amount, DateTime paymentDate, string referenceNumber, string bankName) : base(amount, paymentDate)
    {
        ReferenceNumber = referenceNumber ?? throw new ArgumentNullException(nameof(referenceNumber));
        BankName = bankName ?? throw new ArgumentNullException(nameof(bankName));
    }

    public override string GetReference() => $"TRF-{ReferenceNumber}";
}

public class ChequePayment : PaymentMethod
{
    public string ChequeNumber { get; private set; }
    public string BankName { get; private set; }
    public string BranchName { get; private set; }

    public ChequePayment(decimal amount, DateTime paymentDate, string chequeNumber, string bankName, string branchName) : base(amount, paymentDate)
    {
        ChequeNumber = chequeNumber ?? throw new ArgumentNullException(nameof(chequeNumber));
        BankName = bankName ?? throw new ArgumentNullException(nameof(bankName));
        BranchName = branchName ?? throw new ArgumentNullException(nameof(branchName));
    }

    public override string GetReference() => $"CHQ-{ChequeNumber}";
}

public class CardPayment : PaymentMethod
{
    public string AuthorizationCode { get; private set; }
    public string LastFourDigits { get; private set; }
    public string Network { get; private set; }

    public CardPayment(decimal amount, DateTime paymentDate, string authorizationCode, string lastFourDigits, string network) : base(amount, paymentDate)
    {
        AuthorizationCode = authorizationCode ?? throw new ArgumentNullException(nameof(authorizationCode));
        LastFourDigits = lastFourDigits ?? throw new ArgumentNullException(nameof(lastFourDigits));
        Network = network ?? throw new ArgumentNullException(nameof(network));
    }

    public override string GetReference() => $"CARD-{AuthorizationCode}-{LastFourDigits}";
}
