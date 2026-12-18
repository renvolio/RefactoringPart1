using hellowrld2.DTOS._3block;
using hellowrld2.DTOS.block4;
using Microsoft.AspNetCore.Identity;

namespace hellowrld2.Services._3block_validation;

public interface IPasswordHasher
{
    string Hashing(UserPostDTO userPostDto);
    // bool Verify(UserPostDTO userPostDto, string password);
}

public class PasswordHasher : IPasswordHasher
{
    public string Hashing(UserPostDTO userPostDto)
    {
        var hasher = new PasswordHasher<UserPostDTO>();

        var result = hasher.HashPassword(userPostDto, userPostDto.Password);
        
        return result;
    }
}