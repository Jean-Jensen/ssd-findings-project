using System.ComponentModel.DataAnnotations;
using Application.Interfaces;
using Application.Models.Constants;
using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Services;

public class FindingService(
    IFindingRepository findRepo,
    IAuditLogService audit,
    ICurrentUser currentUser) : IFindingService
{
    public async Task<returnFindingDto?> GetFindingWithId(Guid id)
    {
        return await findRepo.GetFindingWithIdAsDto(id);
    }

    public async Task<List<returnFindingDto>> GetAllFindings()
    {
        var result = await findRepo.GetAllFindings();
        return result;
    }

    public async Task<List<SimplifiedFindingDto>> GetAllSimplifiedFindings()
    {
        return await findRepo.GetAllSimplifiedFindings();
    }

    public async Task<List<SimplifiedFindingDto>> GetAllRelatedFindings(Guid findingId)
    {
        return await findRepo.GetAllRelatedFindings(findingId);
    }

    public async Task<bool> AddRelatedFinding(Guid finding1Id, Guid finding2Id, string comment)
    {
        return await findRepo.AddRelatedFinding(finding1Id, finding2Id, comment);
    }

    public async Task<bool> DeleteRelatedFinding(RelatedFinding related)
    {
        return await findRepo.DeleteRelatedFinding(related);
    }

    public async Task<bool> AddFinding(Finding finding)
    {
        NormalizeSeverity(finding);

        // Set the id here so the audit row can reference it before the insert.
        if (finding.FindingId == Guid.Empty)
            finding.FindingId = Guid.NewGuid();

        // Audit row is saved in the same SaveChanges/transaction as the finding (FIND-06).
        Audit(finding.FindingId, AuditActionConstants.Created);
        return await findRepo.AddFinding(finding);
    }

    public async Task<bool> UpdateFinding(UpdateFindingDto finding)
    {
        NormalizeSeverityDto(finding);

        var existing = await findRepo.GetFindingWithId(finding.FindingId)
                       ?? throw new ValidationException("The finding does not exist.");

        // One audit row per changed field (FIND-06). AuditLogService blanks the
        // old/new values for "details" because that field is encrypted (FIND-11).
        AuditIfChanged(existing.FindingId, "title", existing.Title, finding.Title);
        AuditIfChanged(existing.FindingId, "details", existing.Details, finding.Details);
        AuditIfChanged(existing.FindingId, "affected_asset", existing.AffectedAsset, finding.AffectedAsset);
        AuditIfChanged(existing.FindingId, "severity", existing.Severity, finding.Severity);
        AuditIfChanged(existing.FindingId, "status", existing.Status, finding.Status);
        AuditIfChanged(existing.FindingId, "due_date",
            existing.DueDate?.ToString("O"), finding.DueDate?.ToString("O"));

        // Copy only the editable fields onto the tracked entity, so a client cannot
        // overwrite CreatorId, ReporterEmail, CreatedAt or DiscoveryDate.
        existing.Title = finding.Title;
        existing.Details = finding.Details;
        existing.AffectedAsset = finding.AffectedAsset;
        existing.Severity = finding.Severity;
        existing.Status = finding.Status;
        if (finding.DueDate != null)
        {
            existing.DueDate = DateOnly.FromDateTime(finding.DueDate??DateTime.Now); // "DateTime.Now" is just to make the error go away (try removing it to see what i mean)
        }
        
        Console.WriteLine("---------------TEST DUE DATE: " + finding.DueDate);

        return await findRepo.UpdateFinding(existing);
    }
    
    public async Task<bool> AssignUserToFinding(Guid findingId, Guid userId)
    {
        return await findRepo.AssignUserToFinding(findingId, userId);
    }

    public async Task<bool> RemoveUserFromFinding(Guid findingId, Guid userId)
    {
        return await RemoveUserFromFinding(findingId, userId);
    }


    private void AuditIfChanged(Guid findingId, string field, string? oldValue, string? newValue)
    {
        if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
            Audit(findingId, AuditActionConstants.Updated, field, oldValue, newValue);
    }

    private void Audit(Guid findingId, string action,
        string? field = null, string? oldValue = null, string? newValue = null)
    {
        audit.Log(findingId, currentUser.UserId, currentUser.Email ?? "anonymous",
            action, field, oldValue, newValue);
    }

    private static void NormalizeSeverity(Finding finding)
    {
        if (string.IsNullOrWhiteSpace(finding.Severity))
            finding.Severity = null;
    }
    private static void NormalizeSeverityDto(UpdateFindingDto finding)
    {
        if (string.IsNullOrWhiteSpace(finding.Severity))
            finding.Severity = null;
    }

    

    
    
}
