using System;

namespace SchoolERP.Application.Exceptions;

public class AccountingConcurrencyException : Exception
{
    public AccountingConcurrencyException()
        : base("The accounting record changed after it was loaded. Reload and try again.")
    {
    }

    public AccountingConcurrencyException(string message)
        : base(message)
    {
    }

    public AccountingConcurrencyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
