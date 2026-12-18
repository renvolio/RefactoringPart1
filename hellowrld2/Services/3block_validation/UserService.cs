using hellowrld2.DBContext;
using hellowrld2.DTOS;
using hellowrld2.DTOS._3block;
using hellowrld2.Models.block3_validation;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services._3block_validation;

public interface IUserService
{
    // Task<> CheckEmail();
    Task<UserIdDTO> UserPost(UserPostDTO userPostDto);
    Task< IEnumerable<UserGetDTO>> UserGet ();
}

public class UserService : IUserService
{
    private readonly Context_3_validation _context;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(Context_3_validation context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }


    public async Task<UserIdDTO?> UserPost(UserPostDTO userPostDto)
    {

        var IsHavingEmail =  await _context.Users.AnyAsync(user => user.Email == userPostDto.Email);
        if (IsHavingEmail)
        {
            return null;
        }
        var user = new User()
        {
            DisplayName = userPostDto.DisplayName,
            Email = userPostDto.Email,
            PhoneNumber = userPostDto.PhoneNumber,
            PasswordHash = _passwordHasher.Hashing(userPostDto)
        };

        _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        var userIdDto = new UserIdDTO()
        {
            Id = user.Id
        };
        return userIdDto;
    }

    public async Task<IEnumerable<UserGetDTO>> UserGet()
    {

        var result  =  _context.Users.Select(user => new UserGetDTO
        {
            Id = user.Id,
            DisplayName = user.DisplayName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber
        });
        
        return await result.ToListAsync();
    }
}