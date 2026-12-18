using Application.Models.Dtos;
using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IImageRepository
{
    public Task<List<Image>> GetAllImages();

    public Task<List<ImageReturnDto>> GetAllImagesfromFinding(Guid findingId);

    public Task<Image> GetImage(Guid id);

    public Task<bool> AddImage(Image image);

    public Task<bool> AddImageToFindng(Guid findingId, Guid imageId);
    
    public Task<bool> DeleteImage(Guid imageId);

}