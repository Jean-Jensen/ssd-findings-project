using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class SimplifiedFindingDto
{
    public Guid FindingId { get; set; }

    public string Title { get; set; } = null!;

    public static SimplifiedFindingDto fromRelatedFinding(RelatedFinding finding, Guid findingId)
    {
        if (finding.Finding1.FindingId ==
            findingId) //choose the related finding, not the one that we're looking for relations to
        {
            return new SimplifiedFindingDto()
            {
                FindingId = finding.Finding2.FindingId,
                Title = finding.Finding2.Title,
            };
        }
        else
        {
            return new SimplifiedFindingDto()
            {
                FindingId = finding.Finding1.FindingId,
                Title = finding.Finding1.Title,
            };
        }
    }

    public static SimplifiedFindingDto fromFinding(Finding finding)
    {
        return new SimplifiedFindingDto()
        {
            FindingId = finding.FindingId,
            Title = finding.Title,
        };
    }
}