using Application.Interfaces;
using Application.Models.Constants;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Controllers;


[Route(ControllerRoute)]
[ApiController]
[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
public class ImageController(IImageService service) : ControllerBase
{
    public const string ControllerRoute = "api/image/";
    
    
    [HttpGet("get-all")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<List<Image>>  GetAllImages()
    {
        var result = await service.GetAllImages();
        return result;
    }
    
    [HttpGet("{id}")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<Image> GetImage(Guid id)
    {
        var result = await service.GetImage(id);
        return result;
    }
    
    [HttpGet("finding/{id}")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<List<ImageReturnDto>> GetImagesFromFinding([FromRoute] Guid id)
    {
        var result = await service.GetAllImagesfromFinding(id);
        return result;
    }
    
    [HttpPost("add")]
    [Authorize(Policy = PolicyConstants.CanCreateFindings)]
    public async Task<IActionResult> AddImage(ImageDto image)
    {
        var result = await service.AddImage(image);
        return Ok(result);
    }
    
    [HttpDelete("delete/{id}")]
    [Authorize(Policy = PolicyConstants.CanCreateFindings)]
    public async Task<IActionResult> DeleteImage([FromRoute] Guid id)
    {
        var result = await service.DeleteImage(id);
        return Ok(result);
    }
    
    /*[HttpPost("add-test")]
    [Authorize(Policy = PolicyConstants.CanCreateFindings)]
    public async Task<IActionResult> AddImageTest(IFormFile image)
    {
        var result = await service.AddImage(image);
        return Ok(result);
    }*/
    
    
}