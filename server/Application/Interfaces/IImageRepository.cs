using Core.Domain.Entities;

namespace Application.Interfaces;

public interface IImageRepository
{
    public Task<List<Image>> GetAllImages();

    public Task<Image> GetImage(Guid id);

    public Task<bool> AddImage(Image image);
}