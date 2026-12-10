using Application.Interfaces;
using Application.Models.Constants;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Controllers.Users;


[Route(ControllerRoute)]
[ApiController]
public class UserLinkController(IUserLinkService service)
{
    public const string ControllerRoute = "api/user-link/";

    [HttpGet("/get-all")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<List<UserLink>> GetAllUserLinks()
    {
        return await service.GetAllUserLinks();
    }
    
}