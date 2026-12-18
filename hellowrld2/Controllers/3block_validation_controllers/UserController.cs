using hellowrld2.DTOS._3block;
using hellowrld2.Services._2block_sort;
using hellowrld2.Services._3block_validation;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers._3block_validation_controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    public async Task<ActionResult<UserIdDTO>> UserPost(UserPostDTO userPostDto)
    {
        var resultGood = await _userService.UserPost(userPostDto);
        if (resultGood == null)
        {
            return Conflict(new { Email = "already exists" });
        }


        return Created("", new { Id = resultGood.Id });
        // или так.
        // return Created("", resultGood); 
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserGetDTO>>> UserGetDto()
    {
        return Ok(await _userService.UserGet());
    }
}