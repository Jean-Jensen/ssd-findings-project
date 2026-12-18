using Application.Interfaces;
using Core.Domain.Entities;
using Infrastructure.Postgres.Scaffolding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Postgres.Repositories;

public class UserLinkRepository(AppDbContext context) : IUserLinkRepository
{
    public async Task<List<UserLink>> GetAllUserLinks()
    {
        var userLinks = await context.UserLinks.ToListAsync();
        return userLinks;
    }
    
    public async Task<UserLink> GetUserLink(Guid id)
    {
        var userLink = await context.UserLinks.Where(u => u.UserId == id).FirstOrDefaultAsync();
        if (userLink == null)
        {
            throw new Exception("no user with that ID exists");
        }
        return userLink;
    }
    
    public async Task<bool> DoesUserExist(Guid id)
    {
        var userLink = await context.UserLinks.Where(u => u.UserId == id).FirstOrDefaultAsync();
        if (userLink == null)
        {
            return false;
        }
        else
        {
            return true;
        }
        
    }

    public async Task<bool> AddUserLink(UserLink user)
    {
        await context.AddAsync(user);
        await context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> AddUserLinkIfDoesntExist(UserLink user)
    {
        if (await DoesUserExist(user.UserId))
        {
            return true; 
        }
        else
        {
            return await AddUserLink(user);
        }
        
    }
    
}