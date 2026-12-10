using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IFindingRepository
{
    public Task<Finding?> GetFindingWithId(Guid id);

    public Task<returnFindingDto?> GetFindingWithIdAsDto(Guid id);

    public Task<List<returnFindingDto>> GetAllFindings();

    public Task<bool> AddFinding(Finding finding);

    public Task<bool> UpdateFinding(Finding finding);
    
    public Task<bool> AssignUserToFinding(Guid findingId, Guid userId);

    public Task<bool> RemoveUserFromFinding(Guid findingId, Guid userId);

}