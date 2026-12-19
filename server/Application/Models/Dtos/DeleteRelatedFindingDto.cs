using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class DeleteRelatedFindingDto
{
    public Guid finding1Id { get; set; }
    public Guid finding2Id { get; set; }
    public string comment { get; set; }

    public static RelatedFinding toRelatedFinding(DeleteRelatedFindingDto dto)
    {
        return new RelatedFinding
        {
            Finding1Id = dto.finding1Id,
            Finding2Id = dto.finding2Id,
            Comment = dto.comment,
        };
    }
}