using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IUserLinkRepository
{
    public Task<List<UserLink>> GetAllUserLinks();
    
    public Task<bool> AddUserLink(UserLink user);

    public Task<bool> AddUserLinkIfDoesntExist(UserLink user);


}