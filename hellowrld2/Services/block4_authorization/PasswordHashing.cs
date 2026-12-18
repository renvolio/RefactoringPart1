using hellowrld2.DTOS.block4;
using hellowrld2.Models;
using Microsoft.AspNetCore.Identity;

namespace hellowrld2.Services.block4_authorization;

public interface IPasswordHashing
{
    string Hashing(UserRegisterDTO userRegisterDto);

    bool Verify(User user, string passwordFromLogin);
}

public class PasswordHashing : IPasswordHashing
{
    public string Hashing(UserRegisterDTO userRegisterDto)
    {
        var hasher = new PasswordHasher<UserRegisterDTO>();

        var result = hasher.HashPassword(userRegisterDto, userRegisterDto.Password);

        return result;
    }

    public bool Verify(User user, string passwordFromLogin)
    {
        var hasher = new PasswordHasher<User>();

        var result = hasher.VerifyHashedPassword(user, user.PasswordHash, passwordFromLogin);
        return (result != PasswordVerificationResult.Failed);
    }
    
}