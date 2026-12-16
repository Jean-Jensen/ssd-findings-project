using Application.Interfaces;
using Core.Domain.Entities;
using Infrastructure.Postgres.Scaffolding;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Postgres.Repositories;

public class ImageRepository(AppDbContext context) : IImageRepository
{
    public async Task<List<Image>> GetAllImages()
    {
        var imgs = await context.Images.ToListAsync();
        return imgs;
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
    
}