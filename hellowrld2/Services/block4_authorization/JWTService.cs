using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using hellowrld2.DTOS.block4;
using hellowrld2.Infrastructure;
using hellowrld2.Models;
using Microsoft.IdentityModel.Tokens;

namespace hellowrld2.Services.block4_authorization;

public interface IJWTService
{
    string GenerateAccesToken(UserMeDTO userMeDto);
    string GenerateRefreshToken();
}

public class JWTService : IJWTService
{
    public string GenerateAccesToken(UserMeDTO userDto)
    {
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

        return result;
    }

    public string GenerateRefreshToken()
    {
        return  Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
    }
}