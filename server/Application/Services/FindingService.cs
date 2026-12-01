using Application.Interfaces;
using Core.Domain.Entities;

namespace Application.Services;

public class FindingService(IFindingRepository findRepo) : IFindingService
{
    public async Task<Finding?> GetFindingWithId(Guid id)
    {
        return await findRepo.GetFindingWithId(id);
    }

    public async Task<List<Finding>> GetAllFindings()
    {
        return await findRepo.GetAllFindings();
    }

    public async Task<bool> AddFinding(Finding finding)
    {
        NormalizeSeverity(finding);
        return await findRepo.AddFinding(finding);
    }

    public async Task<bool> UpdateFinding(Finding finding)
    {
        NormalizeSeverity(finding);
        return await findRepo.UpdateFinding(finding);
    }

    private static void NormalizeSeverity(Finding finding)
    {
        if (string.IsNullOrWhiteSpace(finding.Severity))
            finding.Severity = null;
    }
}
