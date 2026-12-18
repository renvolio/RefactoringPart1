using hellowrld2.DTOS.block4;
using hellowrld2.Models;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services.block4_authorization;

public interface IAuthService
{
    Task<Guid?> Register(UserRegisterDTO userRegisterDto);

    Task<string?> Login(UserLoginDTO userLoginDto);

    Task<bool> Logout(string token);
    Task<UserMeDTO?> Me(string token);

//3.2 задание
    Task<UserMeDTO?> LoginJWT(UserLoginDTO userLoginDto);

// 3.3 задание про аксес и рефреш
    Task<JWTDTO?> LoginJWTandRefresh(UserLoginDTO userLoginDto);

    Task<JWTDTO?> Refresh(RefreshTokenDTO refreshTokenDto);

    Task<bool> LogoutAccessAndRefresh(RefreshTokenDTO refreshTokenDto);
}

public class AuthService : IAuthService
{
    private readonly _4AuthorizationContext _context;
    private readonly IPasswordHashing _passwordHashing;
    private readonly IJWTService _jwtService;

    public AuthService(_4AuthorizationContext context, IPasswordHashing passwordHashing, IJWTService jwtService)
    {
        _context = context;
        _passwordHashing = passwordHashing;
        _jwtService = jwtService;
    }

    public async Task<Guid?> Register(UserRegisterDTO userRegisterDto)
    {
        // проверка уникальнотси емаила
        var cheking = await _context.Users.AnyAsync(p => userRegisterDto.Email == p.Email);
        if (cheking)
        {
            return null;
        }

        // хешировать пароль

        var password = _passwordHashing.Hashing(userRegisterDto);
        // добовляем в бд.

        var x = await _context.Users.AddAsync(new User()
        {
            Email = userRegisterDto.Email,
            CreatedAt = DateTime.UtcNow,
            PasswordHash = password,
            Role = userRegisterDto.Role,
        });
        await _context.SaveChangesAsync();

        return x.Entity.Id;
    }

    public async Task<string?> Login(UserLoginDTO userLoginDto)
    {
        // 1 проверка пароля и емаил

        // 
        var userFromDb = await _context.Users.FirstOrDefaultAsync(p => p.Email == userLoginDto.Email);

        if (userFromDb == null || !_passwordHashing.Verify(userFromDb, userLoginDto.Password))
        {
            return null;
        }

        var session = await _context.Sessions.AddAsync(new Session()
        {
            Token = Guid.NewGuid().ToString(),
            UserId = userFromDb.Id,
            UntilDate = DateTime.UtcNow.AddMinutes(1)
        });
        await _context.SaveChangesAsync();

        return session.Entity.Token;
    }

    public async Task<bool> Logout(string token)
    {
        var sessionModel = await _context.Sessions.FirstOrDefaultAsync(session => session.Token == token);
        if (sessionModel == null)
        {
            return false;
        }
        else
        {
            _context.Sessions.Remove(sessionModel);
            await _context.SaveChangesAsync();
            return true;
        }
    }

    public async Task<UserMeDTO?> Me(string token)
    {
        var sessionModel = await _context.Sessions.FirstOrDefaultAsync(session => session.Token == token);
        if (sessionModel == null)
        {
            return null;
        }

        if (sessionModel.UntilDate < DateTime.UtcNow)
        {
            // удаляем из бд если протух дедлайн
            _context.Sessions.Remove(sessionModel);
            await _context.SaveChangesAsync();

            return null;
        }


        var userModel = await _context.Users.FirstOrDefaultAsync(user => user.Id == sessionModel.UserId);


        var userMeDto = new UserMeDTO()
        {
            CreatedAt = userModel.CreatedAt,
            Email = userModel.Email,
            Id = userModel.Id,
            Role = userModel.Role
        };

        return userMeDto;
    }


    public async Task<UserMeDTO?> LoginJWT(UserLoginDTO userLoginDto)
    {
        var userFromDb = await _context.Users.FirstOrDefaultAsync(p => p.Email == userLoginDto.Email);

        if (userFromDb == null || !_passwordHashing.Verify(userFromDb, userLoginDto.Password))
        {
            return null;
        }
        else
        {
            // чтобы аксес сегенрировать в его вторую часть надо это все передать.
            var userMeDto = new UserMeDTO()
            {
                Id = userFromDb.Id,
                CreatedAt = userFromDb.CreatedAt,
                Email = userFromDb.Email,
                Role = userFromDb.Role
            };
            return userMeDto;
        }
    }


    // 3 Задание
    public async Task<JWTDTO?> LoginJWTandRefresh(UserLoginDTO userLoginDto)
    {
        var userFromDb = await _context.Users.FirstOrDefaultAsync(p => p.Email == userLoginDto.Email);

        if (userFromDb == null || !_passwordHashing.Verify(userFromDb, userLoginDto.Password))
        {
            return null;
        }
        else
        {
            var accessToken = _jwtService.GenerateAccesToken(new UserMeDTO()
            {
                Id = userFromDb.Id,
                CreatedAt = userFromDb.CreatedAt,
                Email = userFromDb.Email,
                Role = userFromDb.Role
            });

            var refreshToken = _jwtService.GenerateRefreshToken();

            _context.RefreshTokens.Add(new RefreshToken()
            {
                Token = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                UserId = userFromDb.Id
            });

            await _context.SaveChangesAsync();
            return new JWTDTO()
            {
                Access = accessToken,
                Refresh = refreshToken
            };
        }
    }

    public async Task<JWTDTO?> Refresh(RefreshTokenDTO refreshTokenDto)
    {
        var refreshTokenFromDb =
            await _context.RefreshTokens.FirstOrDefaultAsync(refreshToken =>
                refreshToken.Token == refreshTokenDto.RefreshToken);
        if (refreshTokenFromDb == null || refreshTokenFromDb.ExpiresAt < DateTime.UtcNow || !refreshTokenFromDb.IsValid)
        {
            return null;
        }
        else
        {
            //1- генерим аксес токен и рефреш.
            // нам нужен дтоМе
            // достанем по инклюду из юзера
            var userFromDb = await _context.Users.FirstOrDefaultAsync(p => p.Id == refreshTokenFromDb.UserId);
            var newAccessToken = _jwtService.GenerateAccesToken(new UserMeDTO()
            {
                Id = userFromDb.Id,
                CreatedAt = userFromDb.CreatedAt,
                Email = userFromDb.Email,
                Role = userFromDb.Role
            });
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // 2- делаю невалидным рефреш
            // просто уже у моего обйекта рефрештокенфромдб меняю исвалид. Апотом  _context.SaveChangesAsync();

            refreshTokenFromDb.IsValid = false;
            // 3 - новый рефреш токен сохраняю в бд.

            _context.RefreshTokens.Add(new RefreshToken()
            {
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                Token = newRefreshToken,
                UserId = userFromDb.Id
            });

            await _context.SaveChangesAsync();
            return new JWTDTO()
            {
                Access = newAccessToken,
                Refresh = newRefreshToken
            };
        }
    }

    public async Task<bool> LogoutAccessAndRefresh(RefreshTokenDTO refreshTokenDto)
    {
        var refreshTokenFromDb =
            await _context.RefreshTokens.FirstOrDefaultAsync(refreshToken =>
                refreshToken.Token == refreshTokenDto.RefreshToken);
        if (refreshTokenFromDb == null || refreshTokenFromDb.ExpiresAt < DateTime.UtcNow || !refreshTokenFromDb.IsValid)
        {
            return false;
        }
        else
        {
            // либо его удаляем либо ставим, что он не валидный.
            refreshTokenFromDb.IsValid = false;
            // _context.RefreshTokens.Remove(refreshTokenFromDb);
            // await _context.SaveChangesAsync();
            return true;
        }
    }
}