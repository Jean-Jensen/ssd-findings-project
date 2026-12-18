using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IImageService
{
    public Task<List<Image>> GetAllImages();

    public Task<List<ImageReturnDto>> GetAllImagesfromFinding(Guid findingId);

    public Task<Image> GetImage(Guid id);

    public Task<bool> AddImage(ImageDto image);
    
    public Task<bool> DeleteImage(Guid imageId);

}