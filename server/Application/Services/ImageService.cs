using Application.Interfaces;
using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Services;

public class ImageService(IImageRepository repo) : IImageService
{
    public async Task<List<Image>> GetAllImages()
    {
        return await repo.GetAllImages();
    }
    
    public async Task<List<ImageReturnDto>> GetAllImagesfromFinding(Guid findingId)
    {
        return await repo.GetAllImagesfromFinding(findingId);
    }
    
    public async Task<Image> GetImage(Guid id)
    {
        return await repo.GetImage(id);
    }
    
    public async Task<bool> AddImage(ImageDto image)
    {
        Image imgObj = ImageDto.toImage(image);
        var result = await repo.AddImage(imgObj);

        if (image.FindingId != null) 
        {
            await repo.AddImageToFindng(image.FindingId, imgObj.ImageId);
        }

        return result;
    }

    public async Task<bool> DeleteImage(Guid imageId)
    {
        return await repo.DeleteImage(imageId);
    }

}