using hellowrld2.DTOS.block4;
using hellowrld2.Models;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services.block4_authorization;

public interface IAuthTask4Service
{
    Task<Guid?> Register(UserRegisterDTO userRegisterDto);
    Task<string?> Login(UserLoginDTO userLoginDto);
    Task<DashboardDTO> GetDasboard();
    Task<IEnumerable<ReportDTO>> GetReports();
    Task<object?> GetProfile(Guid idMe, Guid idTarget, string role);
}

public class AuthTask4Service : IAuthTask4Service
{
    private readonly _4AuthorizationContext _context;
    private readonly IPasswordHashing _passwordHashing;
    private readonly IJWTService _jwtService;

    public AuthTask4Service(_4AuthorizationContext context, IPasswordHashing passwordHashing, IJWTService jwtService)
    {
        _context = context;
        _passwordHashing = passwordHashing;
        _jwtService = jwtService;
    }

    public async Task<Guid?> Register(UserRegisterDTO userRegisterDto)
    {
        var isUnicEmail = await _context.Users.AnyAsync(p => p.Email != userRegisterDto.Email);
        if (!isUnicEmail)
        {
            return null;
        }

        // хэшировать пароль
        var hashedPassword = _passwordHashing.Hashing(userRegisterDto);
        //создать в таблице новую запись

        var newUser = new User
        {
            CreatedAt = DateTime.UtcNow,
            Email = userRegisterDto.Email,
            PasswordHash = hashedPassword,
            Role = userRegisterDto.Role
        };
        _context.Users.Add(newUser);
        await _context.SaveChangesAsync();
        return newUser.Id;
    }

    public async Task<string?> Login(UserLoginDTO userLoginDto)
    {
        var userFromDb = await _context.Users.FirstOrDefaultAsync(user => user.Email == userLoginDto.Email);
        if (userFromDb == null)
        {
            return null;
        }

        if (!_passwordHashing.Verify(userFromDb, userLoginDto.Password))
        {
            return null;
        }

        var x = _jwtService.GenerateAccesToken(new UserMeDTO()
        {
            CreatedAt = userFromDb.CreatedAt,
            Email = userFromDb.Email,
            Id = userFromDb.Id,
            Role = userFromDb.Role
        });
        return x;
    }

    public async Task<DashboardDTO> GetDasboard()
    {
        //  считаем общее колв-о и юзеров и репортов
        int totalUsers = await _context.Users.CountAsync();
        // и так же репорты все
        int totalReports = await _context.Reports.CountAsync();
        return new DashboardDTO { TotalReports = totalReports, TotalUsers = totalUsers };
    }

    public async Task<IEnumerable<ReportDTO>> GetReports()
    {
        var reports = await _context.Reports.Select(p => new ReportDTO()
        {
            CreatedAt = p.CreatedAt,
            Id = p.Id,
            Reason = p.Reason
        }).ToListAsync();
        return reports;
    }

    public async Task<object?> GetProfile(Guid idMe, Guid idTarget, string role)
    {
        // надо вернуть если он на самого себя глядит
        // как узнать что он заправшивает свой профиль?

        var target = await _context.Users.FirstOrDefaultAsync(p => p.Id == idTarget);
        if (target == null)
        {
            return null;
        }

        if (idMe == idTarget || role == "admin")
        {
            return new
            {
                id = target.Id, email = target.Email, role = target.Role,
                create_at = target.CreatedAt
            };
        }


        if (role == "moderator")
        {
            return new
            {
                id = target.Id, email = target.Email, role = target.Role,
                create_at = target.CreatedAt
            };
        }

        // ПО дефолту юзер смотрит не свой профиль
        return new
        {
            id = target.Id, email = target.Email
        };
    }
}