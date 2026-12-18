using Core.Domain.Entities;

namespace Application.Models.Dtos;

//returning the raw image object was reacting a cycle of returning images, which returned findings, which returned images, which returned findings....
public class ImageReturnDto
{
    public Guid ImageId { get; set; }

    public string Title { get; set; } = null!;

    public byte[] Image1 { get; set; } = null!;

    public static ImageReturnDto fromImage(Image img)
    {
        return new ImageReturnDto
        {
            ImageId = img.ImageId,
            Title = img.Title,
            Image1 = img.Image1
        };
    }
}