using System.Security.Claims;
using Application.Interfaces;
using Application.Models.Constants;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Controllers;


[Route(ControllerRoute)]
[ApiController]
public class FindingController(IFindingService service, IKeycloakAdminClient keycloak) : ControllerBase
{
    public const string ControllerRoute = "api/finding/";
    
    [HttpGet("{id}")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<ActionResult<returnFindingDto>> GetFindingWithId([FromRoute] Guid id)
    {
        var result = await service.GetFindingWithId(id);
        if (result == null)
        {
            return BadRequest("The finding you're looking for doesn't exist");
        }
        return Ok(result);
    }
    
    [HttpGet("get-all")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<ActionResult<List<returnFindingDto>>> GetAllFindings()
    {
        var result = await service.GetAllFindings();
        return Ok(result);
    }

    [HttpGet("get-all-simplified")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<ActionResult<List<SimplifiedFindingDto>>> GetAllSimplifiedFindings()
    {
        var result = await service.GetAllSimplifiedFindings();
        return Ok(result);
    }

    [HttpPost("add")]
    [AllowAnonymous]
    public async Task<ActionResult<bool>> AddFinding([FromBody] FindingDto finding)
    {
        var actorId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        //the person sending this request should not have authority over creatorID
        //it's something the system should know (if they're logged in. otherwise null since guests need to add findings too) 
        if (!string.IsNullOrEmpty(actorId))
        {
            var currentRoles = await keycloak.GetRoleMappingsAsync(actorId);
            
            if((await keycloak.GetRoleMappingsAsync(actorId)).Any(role => role.Name == RoleConstants.PM) || (await keycloak.GetRoleMappingsAsync(actorId)).Any(role => role.Name == RoleConstants.Analyst))
            {
                finding.CreatorId = new Guid(actorId);
            }
            else
            {
                //logged in users can only create a finding if they're a PM or Analyst
                return Forbid();
            }
            
            
        }
        else
        {
            
            finding.CreatorId = null;
        }

        finding.Status = "New"; //should be "New" if we just created it
        await service.AddFinding(FindingDto.ToFinding(finding));
        return Ok(true);
    }

    [HttpPatch("update")]
    [Authorize(Policy = PolicyConstants.CanUpdateFindings)]
    public async Task<ActionResult<bool>> UpdateFinding([FromBody] UpdateFindingDto finding)
    {
        Console.WriteLine(finding);
        await service.UpdateFinding(finding);
        return Ok();
    }
    
    [HttpPatch("assign-user")]
    [Authorize(Policy = PolicyConstants.CanAssignFindings)]
    public async Task<ActionResult<bool>> AssignUserToFinding([FromBody] UserFindingDto dto)
    {
        var result = await service.AssignUserToFinding(dto.FindingId, dto.UserId);
        return Ok(result);
    }
    
    [HttpPatch("remove-user")]
    [Authorize(Policy = PolicyConstants.CanAssignFindings)]
    public async Task<ActionResult<bool>> RemoveUserFromFinding([FromBody] UserFindingDto dto)
    {
        var result = await service.RemoveUserFromFinding(dto.FindingId, dto.UserId);
        return Ok(result);
    }

    [HttpGet("get-related/{findingId}")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<List<SimplifiedFindingDto>> GetAllRelatedFindings([FromRoute] Guid findingId)
    {
        return await service.GetAllRelatedFindings(findingId);
    }

    [HttpPost("add-related")]
    [Authorize(Policy = PolicyConstants.CanUpdateFindings)]
    public async Task<bool> AddRelatedFinding([FromBody] AddRelatedFindingDto dto)
    {
        return await service.AddRelatedFinding(dto.finding1Id, dto.finding2Id, dto.comment);
    }

    [HttpDelete("delete-related")]
    [Authorize(Policy = PolicyConstants.CanUpdateFindings)]
    public async Task<bool> DeleteRelatedFinding([FromBody] DeleteRelatedFindingDto related)
    {
        return await service.DeleteRelatedFinding(DeleteRelatedFindingDto.toRelatedFinding(related));
    }
    
}
