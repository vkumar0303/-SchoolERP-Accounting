using System;

namespace SchoolERP.Application.Exceptions;

public class FeeConcurrencyException : Exception
{
    public FeeConcurrencyException(string entityName, Guid id)
        : base($"The {entityName} with ID {id} was modified by another process. Please reload and try again.")
    {
    }

    public FeeConcurrencyException(string message) : base(message)
    {
    }
}
