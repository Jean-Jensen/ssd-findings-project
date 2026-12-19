using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class UpdateFindingDto
{
    public Guid FindingId { get; set; }

    public string Title { get; set; } = null!;

    public string Details { get; set; } = null!;

    public string AffectedAsset { get; set; } = null!;

    public string? Severity { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? DueDate { get; set; }

    /*public static Finding toFinding(UpdateFindingDto dto)
    {
        return new Finding
        {
            FindingId = dto.FindingId,
            Title = dto.Title,
            Details = dto.Details,
            AffectedAsset = dto.AffectedAsset,
            Severity = dto.Severity,
            Status = dto.Status,
            DiscoveryDate = default,
            DueDate = null,
            CreatorId = null,
            ReporterEmail = null,
            CreatedAt = default,
            AuditLogs = null,
            Creator = null,
            Users = null
        };
    }

    public static UpdateFindingDto fromFinding(Finding finding)
    {
        
    }*/
    
    
}