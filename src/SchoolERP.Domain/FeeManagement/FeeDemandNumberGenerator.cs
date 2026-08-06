using System;

namespace SchoolERP.Domain.FeeManagement;

public class FeeDemandNumberGenerator : IFeeDemandNumberGenerator
{
    public string Generate(string organizationCode, string academicSessionName, long sequenceNumber)
    {
        if (string.IsNullOrWhiteSpace(organizationCode))
            throw new ArgumentException("Organization code cannot be null or empty.", nameof(organizationCode));

        if (string.IsNullOrWhiteSpace(academicSessionName))
            throw new ArgumentException("Academic session name cannot be null or empty.", nameof(academicSessionName));

        if (sequenceNumber <= 0)
            throw new ArgumentOutOfRangeException(nameof(sequenceNumber), "Sequence number must be greater than zero.");

        // Clean up inputs (e.g. 2024-2025 -> 2024-25 if we wanted to, but we'll use exactly what is provided)
        return $"DEM/{organizationCode.Trim().ToUpperInvariant()}/{academicSessionName.Trim()}/{sequenceNumber:D6}";
    }
}
