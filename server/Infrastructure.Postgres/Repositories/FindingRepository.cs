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
        var finding = await context.Findings.Where(f => f.FindingId == id).Include(f => f.Users)
            .Select(x => returnFindingDto.fromFinding(x)).FirstOrDefaultAsync();
        return finding;
    }

    public async Task<List<returnFindingDto>> GetAllFindings()
    {
        var findings = await context.Findings.Include(f => f.Users).Select(x => returnFindingDto.fromFinding(x))
            .ToListAsync();
        return findings;
    }
    
    public async Task<List<SimplifiedFindingDto>> GetAllSimplifiedFindings()
    {
        var simFinding = await context.Findings
            .Select(x => SimplifiedFindingDto.fromFinding(x)).ToListAsync();

        return simFinding;
    }

    public async Task<List<SimplifiedFindingDto>> GetAllRelatedFindings(Guid findingId)
    {
        //get all related findings where one of the IDs is our finding, then get the other finding as a simplified object
        var related = await context.RelatedFindings.Where(f => f.Finding1Id == findingId || f.Finding2Id == findingId)
            .Include(rf => rf.Finding1).Include(rf => rf.Finding2)
            .Select(x => SimplifiedFindingDto.fromRelatedFinding(x, findingId))
            .ToListAsync();

        return related;
    }

    public async Task<bool> AddRelatedFinding(Guid finding1Id, Guid finding2Id, string comment)
    {
        var related = new RelatedFinding
        {
            Finding1Id = finding1Id,
            Finding2Id = finding2Id,
            Comment = comment,
        };
        await context.RelatedFindings.AddAsync(related);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteRelatedFinding(RelatedFinding related)
    {
        var check = await context.RelatedFindings
            .Where(rf => (rf.Finding1Id == related.Finding1Id && rf.Finding2Id == related.Finding2Id) 
                         || (rf.Finding2Id == related.Finding1Id && rf.Finding1Id == related.Finding2Id))
            .FirstOrDefaultAsync();

        if (check == null)
        {
            return false;
        }
        
        Console.WriteLine(check);
        context.RelatedFindings.Remove(check);
        await context.SaveChangesAsync();

        return true;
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