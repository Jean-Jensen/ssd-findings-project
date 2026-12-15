using Core.Domain.Entities;

namespace Application.Models.Dtos;

public class UserLinkDto
{
    public Guid UserId { get; set; }

    public string Email { get; set; } = null!;

    public string? DisplayName { get; set; }

    public static UserLinkDto fromUserLink(UserLink user)
    {
        return new UserLinkDto
        {
            UserId = user.UserId,
            Email = user.Email,
            DisplayName = user.DisplayName ?? ""
        };
    }
    
    public static UserLink toUserLink(UserLinkDto user)
    {
        return new UserLink
        {
            UserId = user.UserId,
            Email = user.Email,
            DisplayName = user.DisplayName ?? ""
        };
    }
    
    public static ICollection<UserLinkDto> fromListUserLink(ICollection<UserLink> users)
    {
        ICollection<UserLinkDto> result = new List<UserLinkDto>();

        foreach (var user in users)
        {
            result.Add(new UserLinkDto()
            {
                UserId = user.UserId,
                Email = user.Email,
                DisplayName = user.DisplayName ?? ""
            });
        }

        return result;
    }
    
    public static ICollection<UserLink> toListUser(ICollection<UserLinkDto> users)
    {
        ICollection<UserLink> result = new List<UserLink>();

        foreach (var user in users)
        {
            result.Add(new UserLink()
            {
                UserId = user.UserId,
                Email = user.Email,
                DisplayName = user.DisplayName ?? ""
            });
        }

        return result;
    }
    
}