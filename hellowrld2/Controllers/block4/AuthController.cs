using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using hellowrld2.DTOS.block4;
using hellowrld2.Infrastructure;
using hellowrld2.Services.block4_authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace hellowrld2.Controllers.block4;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("Register")]
    public async Task<ActionResult<Guid?>> Register(UserRegisterDTO userRegisterDto)
    {
        var result = await _authService.Register(userRegisterDto);
        if (result == null)
        {
            return Conflict(new { Email = "already exists" });
        }

        var x = await _authService.Register(userRegisterDto);
        return Ok(x);
    }


    [HttpPost("Login")]
    public async Task<ActionResult> Login(UserLoginDTO userLoginDto)
    {
        var token = await _authService.Login(userLoginDto);
        if (token == null)
        {
            return Unauthorized("НЕправильно что-то");
        }

        Response.Cookies.Append("session", token, new CookieOptions
        {
            HttpOnly = true,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(1)
        });

        return Ok();
    }

    [HttpPost("Logout")]
    public async Task<ActionResult> Logout()
    {
        // получили токен
        var token = Request.Cookies["session"];
        if (token == null)
        {
            return Unauthorized();
        }

        // идем проверять его 
        if (await _authService.Logout(token))
        {
            Response.Cookies.Delete("session");
            return Ok();
        }
        else
        {
            return Unauthorized();
        }
    }


    [HttpGet("Me")]
    public async Task<ActionResult<UserMeDTO?>> Me()
    {
        var token = Request.Cookies["session"];
        if (token == null)
        {
            return Unauthorized();
        }

        var result = await _authService.Me(token);
        if (result == null)
        {
            return Unauthorized();
        }
        else
        {
            return Ok(result);
        }
    }


    //  второе задания с джвт токеном.


    [HttpPost("LoginWithJWT")]
    public async Task<ActionResult> Loginjwt(UserLoginDTO userLoginDto)
    {
        var userDto = await _authService.LoginJWT(userLoginDto);
        if (userDto == null)
        {
            return Unauthorized();
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userDto.Id.ToString()),
            new Claim(ClaimTypes.Email, userDto.Email),
            new Claim(ClaimTypes.Role, userDto.Role),
            new Claim("created_at", userDto.CreatedAt.Value.ToString("o")),
            new Claim("session", Guid.NewGuid().ToString())
        };

        var jwt = new JwtSecurityToken(
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(1),
            signingCredentials: new SigningCredentials(AuthOptions.GetSymmetricSecurityKey(),
                SecurityAlgorithms.HmacSha256)
        );

        var result = new JwtSecurityTokenHandler().WriteToken(jwt);


        return Ok(new { acces_Token = result });
    }

    [Authorize]
    [HttpGet("MeJwt")]
    public async Task<ActionResult<UserMeDTO?>> Mejwt()
    {
        var _id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var _email = User.FindFirst(ClaimTypes.Email)?.Value;
        var _role = User.FindFirst(ClaimTypes.Role)?.Value;
        var _created_at = User.FindFirst("created_at")?.Value;

        return Ok(new
        {
            id = _id,
            email = _email,
            role = _role,
            created_at = _created_at
        });
    }


    // 3 задание ------------------------------------------------------------------------
    [HttpPost("LoginWithJWTAccessRefresh")]
    public async Task<ActionResult> LoginjwtAccessRefresh(UserLoginDTO userLoginDto)
    {
        var tokens = await _authService.LoginJWTandRefresh(userLoginDto);
        if (tokens == null)
        {
            return Unauthorized();
        }
        else
        {
            return Ok(tokens);
        }
    }


    [HttpPost("Refresh")]
    public async Task<ActionResult<JWTDTO>> Refresh(RefreshTokenDTO refreshTokenDto)
    {
        var jwtdto = await _authService.Refresh(refreshTokenDto);

        if (jwtdto == null)
        {
            return Unauthorized();
        }
        else
        {
            return Ok(jwtdto);
        }
    }


    [HttpPost("LogoutAccessAndRefresh")]
    public async Task<ActionResult> LogoutAccessAndRefresh(RefreshTokenDTO refreshTokenDto)
    {
        var result = await _authService.LogoutAccessAndRefresh(refreshTokenDto);

        if (result == false)
        {
            return Unauthorized();
        }
        else
        {
            return Ok();
        }
    }
}