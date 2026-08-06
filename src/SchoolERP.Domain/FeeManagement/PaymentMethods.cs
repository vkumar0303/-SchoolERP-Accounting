using System;
using System.Text.Json.Serialization;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "Type")]
[JsonDerivedType(typeof(CashPayment), "Cash")]
[JsonDerivedType(typeof(ChequePayment), "Cheque")]
[JsonDerivedType(typeof(UPIPayment), "UPI")]
[JsonDerivedType(typeof(BankTransferPayment), "BankTransfer")]
[JsonDerivedType(typeof(CardPayment), "Card")]
public abstract record PaymentMethod(decimal Amount, DateTimeOffset Date)
{
    public abstract void Validate();
    public abstract bool CanBePosted();
    public abstract string GetReference();
    public abstract string GetDisplayText();
}

public record CashPayment(decimal Amount, DateTimeOffset Date) : PaymentMethod(Amount, Date)
{
    public override void Validate()
    {
        if (Amount <= 0) throw new DomainException("Cash amount must be positive.");
    }

    public override bool CanBePosted() => true;
    public override string GetReference() => "CASH";
    public override string GetDisplayText() => $"Cash: {Amount}";
}

public record ChequePayment(decimal Amount, DateTimeOffset Date, string ChequeNumber, string BankName, string Branch) 
    : PaymentMethod(Amount, Date)
{
    public override void Validate()
    {
        if (Amount <= 0) throw new DomainException("Cheque amount must be positive.");
        if (string.IsNullOrWhiteSpace(ChequeNumber)) throw new DomainException("Cheque number is required.");
        if (string.IsNullOrWhiteSpace(BankName)) throw new DomainException("Bank name is required.");
    }

    // Since Cheque Clearance is out of scope for now, we will allow it to be posted. 
    // In the future, this might return false until cleared.
    public override bool CanBePosted() => true; 
    public override string GetReference() => $"CHQ: {ChequeNumber}";
    public override string GetDisplayText() => $"Cheque ({BankName}): {ChequeNumber}";
}

public record UPIPayment(decimal Amount, DateTimeOffset Date, string TransactionId, string RRN, string Provider) 
    : PaymentMethod(Amount, Date)
{
    public override void Validate()
    {
        if (Amount <= 0) throw new DomainException("UPI amount must be positive.");
        if (string.IsNullOrWhiteSpace(TransactionId)) throw new DomainException("UPI Transaction ID is required.");
    }

    public override bool CanBePosted() => true;
    public override string GetReference() => $"UPI: {TransactionId}";
    public override string GetDisplayText() => $"UPI ({Provider}): {TransactionId}";
}

public record BankTransferPayment(decimal Amount, DateTimeOffset Date, string ReferenceNumber, string BankName) 
    : PaymentMethod(Amount, Date)
{
    public override void Validate()
    {
        if (Amount <= 0) throw new DomainException("Transfer amount must be positive.");
        if (string.IsNullOrWhiteSpace(ReferenceNumber)) throw new DomainException("Reference number is required.");
    }

    public override bool CanBePosted() => true;
    public override string GetReference() => $"TRF: {ReferenceNumber}";
    public override string GetDisplayText() => $"Bank Transfer ({BankName}): {ReferenceNumber}";
}

public record CardPayment(decimal Amount, DateTimeOffset Date, string AuthorizationCode, string LastFourDigits, string Network) 
    : PaymentMethod(Amount, Date)
{
    public override void Validate()
    {
        if (Amount <= 0) throw new DomainException("Card amount must be positive.");
        if (string.IsNullOrWhiteSpace(AuthorizationCode)) throw new DomainException("Authorization code is required.");
    }

    public override bool CanBePosted() => true;
    public override string GetReference() => $"CARD: {AuthorizationCode}";
    public override string GetDisplayText() => $"{Network} Card ending in {LastFourDigits}";
}
