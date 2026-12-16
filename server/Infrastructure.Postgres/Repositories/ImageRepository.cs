using Application.Interfaces;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Infrastructure.Postgres.Scaffolding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Postgres.Repositories;

public class ImageRepository(AppDbContext context, IFindingRepository findingRepo) : IImageRepository
{
    public async Task<List<Image>> GetAllImages()
    {
        var imgs = await context.Images.ToListAsync();
        return imgs;
    }
    
    public async Task<List<ImageReturnDto>> GetAllImagesfromFinding(Guid findingId)
    {
        var finding = await context.Findings.Where(f => f.FindingId == findingId).Include(f => f.Images).FirstOrDefaultAsync();
        if (finding == null)
        {
            throw new Exception("could not find finding");
        }
        return finding.Images.Select(i => ImageReturnDto.fromImage(i)).ToList();
    }
    
    public async Task<Image> GetImage(Guid id)
    {
        var img = await context.Images.Where(i => i.ImageId == id).FirstOrDefaultAsync();
        if (img == null)
        {
            throw new Exception("no image with that ID exists");
        }
        return img;
    }
    
    public async Task<bool> AddImage(Image image)
    {
        await context.AddAsync(image);
        await context.SaveChangesAsync();
        return true;
    }
    
    public async Task<bool> AddImageToFindng(Guid findingId, Guid imageId)
    {
        var finding = await findingRepo.GetFindingWithId(findingId);
        var img = await context.Images.Where(i => i.ImageId == imageId).FirstOrDefaultAsync();
        if (finding != null && img != null)
        {
            img.Findings.Add(finding);
            await context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
        
    }
    
    public async Task<bool> DeleteImage(Guid imageId)
    {
        var img = await context.Images.Where(i => i.ImageId == imageId).Include(i => i.Findings).FirstOrDefaultAsync();
        if (img != null)
        {
            context.Images.Remove(img);
            await context.SaveChangesAsync();
            return true;
        }
        else
        {
            return false;
        }
        
    }
    
}