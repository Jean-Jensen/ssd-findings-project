using Application.Interfaces;
using Application.Models.Constants;
using Application.Models.Dtos;
using Core.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Rest.Controllers;


[Route(ControllerRoute)]
[ApiController]
public class ImageController(IImageService service) : ControllerBase
{
    public const string ControllerRoute = "api/image/";
    
    [HttpGet("{id}")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<IActionResult>  GetAllImages()
    {
        var result = await service.GetAllImages();
        return Ok(result);
    }
    
    [HttpGet("get-all")]
    [Authorize(Policy = PolicyConstants.CanViewFindings)]
    public async Task<IActionResult> GetImage(Guid id)
    {
        var result = await service.GetImage(id);
        return Ok(result);
    }
    
    [HttpPost("add")]
    [Authorize(Policy = PolicyConstants.CanCreateFindings)]
    public async Task<IActionResult> AddImage(ImageTestDto image)
    {
        var result = await service.AddImage(ImageTestDto.toImage(image));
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