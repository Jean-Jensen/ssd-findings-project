using System.Text;
using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class ImageDto
{
    
    public string Title { get; set; } = null!;

    public string Image1 { get; set; } = null!; 
    //FOR SOME REASON when you generate the client, it turns any byte[] into a string
    //so I've just decided to make this a string and decode it in the backend

    public Guid FindingId { get; set; }

    public static Image toImage(ImageDto dto)
    {
        string[] byteValues = dto.Image1.Split(",");
        byte[] imgBytes = [];

        foreach (var byteVal in byteValues)
        {
            imgBytes = [..imgBytes, byte.Parse(byteVal)] ;
        }
        
        return new Image
        {
            ImageId = Guid.NewGuid(),
            Title = dto.Title,
            Image1 = imgBytes,
        };
    }
}