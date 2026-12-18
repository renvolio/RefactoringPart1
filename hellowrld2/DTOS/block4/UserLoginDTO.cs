using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS.block4;

public class UserLoginDTO
{
    [EmailAddress(ErrorMessage = "Не валидный емаил")]
    public string Email { get; set; }
    public string Password { get; set; }
}