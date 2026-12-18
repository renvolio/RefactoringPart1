using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS.block4;

public class UserRegisterDTO
{
    [EmailAddress(ErrorMessage = "invalid email format")]
    public string Email { get; set; }

    [MinLength(8, ErrorMessage = "must be at least 8 characters")]
    [RegularExpression(@"^(?=.*[0-9])(?=.*[a-zA-Z])[a-zA-Z0-9]+$", ErrorMessage = " только буквы и цифры")]
    public string Password { get; set; }

    [AllowedValues("user", "admin", "moderator", ErrorMessage = "только юзер админ или модератор")]
    public string Role { get; set; }
}