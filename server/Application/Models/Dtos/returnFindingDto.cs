using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class returnFindingDto
{
    public Guid FindingId { get; set; }

    public string Title { get; set; } = null!;

    public string Details { get; set; } = null!;

    public string AffectedAsset { get; set; } = null!;

    public string? Severity { get; set; }

    public string Status { get; set; } = null!;

    public DateOnly DiscoveryDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public Guid? CreatorId { get; set; }

    public string? ReporterEmail { get; set; }

    public DateTime CreatedAt { get; set; }
    
    public virtual UserLinkDto? Creator { get; set; }
    
    public ICollection<UserLinkDto> Users { get; set; } = new List<UserLinkDto>();
    
    public static returnFindingDto fromFinding(Finding finding)
    {
        return new returnFindingDto()
        {
            FindingId = finding.FindingId,
            CreatorId = finding.CreatorId,
            ReporterEmail = finding.ReporterEmail,
            Severity = finding.Severity,
            DiscoveryDate = finding.DiscoveryDate,
            CreatedAt = finding.CreatedAt,
            Title = finding.Title,
            AffectedAsset = finding.AffectedAsset,
            Details = finding.Details,
            Status = finding.Status,
            DueDate = finding.DueDate ?? DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Creator = finding.Creator != null ? UserLinkDto.fromUserLink(finding!.Creator) : null,
            Users = finding.Users.Count> 0 ? UserLinkDto.fromListUserLink(finding.Users) : new List<UserLinkDto>(),
        };
    }
    
    public static Finding toFinding(returnFindingDto finding)
    {
        return new Finding()
        {
            FindingId = finding.FindingId,
            CreatorId = finding.CreatorId,
            ReporterEmail = finding.ReporterEmail,
            Severity = finding.Severity,
            DiscoveryDate = finding.DiscoveryDate,
            CreatedAt = finding.CreatedAt,
            Title = finding.Title,
            AffectedAsset = finding.AffectedAsset,
            Details = finding.Details,
            Status = finding.Status,
            DueDate = finding.DueDate ?? DateOnly.FromDateTime(DateTime.Today.AddDays(30)),
            Users = finding.Users.Count> 0 ? UserLinkDto.toListUser(finding.Users) : new List<UserLink>()
        };
    }
    
}