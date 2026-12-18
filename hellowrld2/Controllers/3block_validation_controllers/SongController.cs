using hellowrld2.DTOS._3block;
using hellowrld2.Services._3block_validation;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers._3block_validation_controllers;
[ApiController]
[Route("api/[controller]")]
public class SongController : ControllerBase
{
    private readonly ISongService _songService;

    public SongController(ISongService songService)
    {
        _songService = songService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<SongGetDTO>>> SongGetDto()
    {
        return Ok(await _songService.GetSongs());
    }
}

