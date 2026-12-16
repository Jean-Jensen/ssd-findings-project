using System.Text;
using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class ImageTestDto
{
    public string Title { get; set; } = null!;

    public string Image1 { get; set; } = null!; 
    //FOR SOME REASON when you generate the client, it turns any byte[] into a string
    //so I've just decided to make this a string and decode it in the backend
    
    public static Image toImage(ImageTestDto dto)
    {
        byte[] imgBytes = Encoding.Default.GetBytes(dto.Image1);
        
        return new Image
        {
            ImageId = Guid.NewGuid(),
            Title = dto.Title,
            Image1 = imgBytes,
            Findings = null
        };
    }
}