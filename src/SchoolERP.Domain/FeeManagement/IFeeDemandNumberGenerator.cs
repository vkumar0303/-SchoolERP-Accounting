namespace SchoolERP.Domain.FeeManagement;

public interface IFeeDemandNumberGenerator
{
    /// <summary>
    /// Generates a deterministic fee demand number based on the organization code, academic session, and allocated sequence number.
    /// Format: DEM/{OrganizationCode}/{Session}/{Sequence}
    /// Example: DEM/ABC/2024-2025/000001
    /// </summary>
    string Generate(string organizationCode, string academicSessionName, long sequenceNumber);
}
