using Application.Interfaces;
using Core.Domain.Entities;

namespace Application.Services;

public class ImageService(IImageRepository repo) : IImageService
{
    public async Task<List<Image>> GetAllImages()
    {
        return await repo.GetAllImages();
    }
    
    public async Task<Image> GetImage(Guid id)
    {
        return await repo.GetImage(id);
    }
    
    public async Task<bool> AddImage(Image image)
    {
        return await repo.AddImage(image);
    }
}