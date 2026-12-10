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

    public async Task<bool> AddUserLink(UserLink user)
    {
        await context.AddAsync(user);
        await context.SaveChangesAsync();
        return true;
    }
}