using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IFindingService
{
    public Task<returnFindingDto?> GetFindingWithId(Guid id);

    public Task<List<returnFindingDto>> GetAllFindings();

    public Task<bool> AddFinding(Finding finding);

    public Task<bool> UpdateFinding(UpdateFindingDto finding);
    
    public Task<bool> AssignUserToFinding(Guid findingId, Guid userId);

    public Task<bool> RemoveUserFromFinding(Guid findingId, Guid userId);

}