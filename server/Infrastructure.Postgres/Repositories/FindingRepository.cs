
using Application.Interfaces;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Infrastructure.Postgres.Scaffolding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Postgres.Repositories;

public class FindingRepository(AppDbContext context) : IFindingRepository
{
    public async Task<Finding?> GetFindingWithId(Guid id)
    {
        var finding = await context.Findings.Where(f => f.FindingId == id).FirstOrDefaultAsync();
        return finding;
    }
    
    public async Task<returnFindingDto?> GetFindingWithIdAsDto(Guid id)
    {
        var finding = await context.Findings.Where(f => f.FindingId == id).Include(f => f.Users).Select(x => returnFindingDto.fromFinding(x)).FirstOrDefaultAsync();
        return finding;
    }
    
    
    
    public async Task<List<returnFindingDto>> GetAllFindings()
    {
        //var findings = await context.Findings.Include(f=> f.Users).ToListAsync();
        var findings = await context.Findings.Include(f => f.Users).Select(x => returnFindingDto.fromFinding(x)).ToListAsync();
        //var findings = await context.Findings.ToListAsync();
        return findings;
    }

    public async Task<bool> AddFinding(Finding finding)
    {
        await context.AddAsync(finding);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateFinding(Finding finding)
    {
        // Attach only if the caller passed an untracked entity; a tracked one is
        // saved as-is so EF updates just the changed columns.
        if (context.Entry(finding).State == EntityState.Detached)
            context.Update(finding);
        await context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> AssignUserToFinding(Guid findingId, Guid userId)
    {
        var finding = await GetFindingWithId(findingId);
        var user = await context.UserLinks.Where(u => u.UserId == userId).FirstOrDefaultAsync();
        if (finding != null && user != null)
        {
            finding.Users.Add(user);
            await context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
        
    }
    
    public async Task<bool> RemoveUserFromFinding(Guid findingId, Guid userId)
    {
        var finding = await GetFindingWithId(findingId);
        var user = await context.UserLinks.Where(u => u.UserId == userId).FirstOrDefaultAsync();
        if (finding != null && user != null)
        {
            finding.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
        
    }
    
}