using System.Security.Claims;
using Application.Interfaces;
using Application.Models.Constants;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Controllers.Users;


[Route(ControllerRoute)]
[ApiController]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class UserLinkController(IUserLinkService service)
{
    public const string ControllerRoute = "api/user-link/";

    [HttpGet("/get-all")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<List<UserLink>> GetAllUserLinks()
    {
        return await service.GetAllUserLinks();
    }
    
    [HttpPost("/add")]
    public async Task<bool> AddIfDoesntExist([FromBody] UserLinkDto dto)
    {
        return await service.AddUserLinkIfDoesntExist(UserLinkDto.toUserLink(dto));
    }
    
}