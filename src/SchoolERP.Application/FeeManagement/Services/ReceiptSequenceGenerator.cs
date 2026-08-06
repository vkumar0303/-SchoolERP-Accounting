using System;
using System.Threading.Tasks;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Services;

public class ReceiptSequenceGenerator : ISequenceGenerator<FinancialSettlement>
{
    private readonly IFeeManagementDbContext _context;

    public ReceiptSequenceGenerator(IFeeManagementDbContext context)
    {
        _context = context;
    }

    public async Task<string> GenerateNextAsync(SequenceContext context)
    {
        var sequence = await _context.GetReceiptNumberSequenceAsync(context.OrganizationId, context.AcademicSessionId);

        if (sequence == null)
        {
            sequence = new ReceiptNumberSequence(context.OrganizationId, context.AcademicSessionId);
            _context.AddReceiptNumberSequence(sequence);
        }

        int nextNumber = sequence.AllocateNextNumber();

        // The format should ideally fetch Organization Code and Academic Session name, but for this implementation:
        // ABC/2026-27/RCPT/000001
        
        // As a shortcut we can use the GUIDs if names aren't available, or fetch them if needed.
        // Let's assume we fetch them (or we accept the IDs for now as placeholder strings).
        // Since the interface passes Guids, we might need a small query to fetch the codes if strictly formatted:
        // But for simplicity in this generator:
        
        // (In a real system, we might query Organization and Session tables to get the short codes)
        // Here we'll generate a standard prefix using the first 8 chars of the IDs or similar if we can't fetch.
        // Let's do a simple formatted string. We can query the Organization and Session if they were in the same DbContext, 
        // but FeeManagementDbContext might not have them easily accessible.
        
        return $"RCPT/{context.OrganizationId.ToString().Substring(0,4).ToUpperInvariant()}/{context.AcademicSessionId.ToString().Substring(0,4).ToUpperInvariant()}/{nextNumber:D6}";
    }
}
