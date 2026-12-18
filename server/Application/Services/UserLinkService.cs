using Application.Interfaces;
using Core.Domain.Entities;

namespace Application.Services;

public class UserLinkService(IUserLinkRepository repo) : IUserLinkService
{
    public async Task<List<UserLink>> GetAllUserLinks()
    {
        return await repo.GetAllUserLinks();
    }

    public async Task<bool> AddUserLink(UserLink user)
    {
        return await repo.AddUserLink(user);
    }
    
    public async Task<bool> AddUserLinkIfDoesntExist(UserLink user)
    {
        return await repo.AddUserLinkIfDoesntExist(user);
    }
}