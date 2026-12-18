using hellowrld2.DTOS._3block;
using hellowrld2.Services._3block_validation;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers._3block_validation_controllers;

[ApiController]
[Route("api/[controller]")]
public class ArtistController : ControllerBase
{
    
    private readonly IArtistService _artistService;

    public ArtistController(IArtistService artistService)
    {
        _artistService = artistService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArtistGetDTO>>> UserGetDto()
    {
        return Ok(await _artistService.GetArtists());
    }
}