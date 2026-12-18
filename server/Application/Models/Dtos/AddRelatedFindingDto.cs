namespace Application.Models.Dtos;

public class AddRelatedFindingDto
{
    public Guid finding1Id { get; set; }
    public Guid finding2Id { get; set; }
    public string comment { get; set; }

}