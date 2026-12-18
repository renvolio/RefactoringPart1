using System.Security.Claims;
using hellowrld2.DTOS.block4;
using hellowrld2.Services.block4_authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers.block4;

[ApiController]
// [Route("api/[controller]")]
public class AuthTask4Controller : ControllerBase
{
    private readonly IAuthTask4Service _authTask4Service;

    public AuthTask4Controller(IAuthTask4Service authTask4Service)
    {
        _authTask4Service = authTask4Service;
    }

    [HttpPost("Register")]
    public async Task<ActionResult> Register(UserRegisterDTO userRegisterDto)
    {
        var x = await _authTask4Service.Register(userRegisterDto);
        if (x == null)
        {
            return Conflict();
        }
        else
        {
            return Ok(new { id = x });
        }
    }

    [HttpPost("Login")]
    public async Task<ActionResult> Login(UserLoginDTO userLoginDto)
    {
        var x = await _authTask4Service.Login(userLoginDto);
        if (x == null)
        {
            return Unauthorized();
        }

        return Ok(new { access_token = x });
    }

    [HttpGet("admin/dashboard")]
    [Authorize(Roles = "admin")] // этот атрибут сам уже говорит что он будет смотреть в загаловке аксес токен
    public async Task<ActionResult<DashboardDTO>> GetDashdoard()
    {
        var x = await _authTask4Service.GetDasboard();
        return Ok(x);
    }

    [HttpGet("moderation/reports")]
    [Authorize(Roles = "admin,moderator")]
    public async Task<ActionResult<DashboardDTO>> GetReports()
    {
        var x = await _authTask4Service.GetReports();
        return Ok(x);
    }

    [HttpGet("user/{user_id}/profile")] // имя тут в  скобках должно совпадать в переменной GetProfile()
    [Authorize]
    public async Task<ActionResult> GetProfile(Guid user_id)
    {
        var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        var x = await _authTask4Service.GetProfile(Guid.Parse(id), user_id, role);

        if (x == null)
        {
            return NotFound();
        }

        return Ok(x);
    }
}