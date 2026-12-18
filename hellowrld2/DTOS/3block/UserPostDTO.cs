using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class UserPostDTO
{
    [EmailAddress(ErrorMessage = "invalid email format")]
    public string Email { get; set; }

    [MinLength(8, ErrorMessage = "must be at least 8 characters")]
    [RegularExpression(@"^(?=.*[0-9])(?=.*[a-zA-Zа-яА-Я]).*$", ErrorMessage = "одна буква и одна цифра")]
    public string Password { get; set; }

    public string DisplayName { get; set; }

    [RegularExpression(@"^\+[1-9]\d{1,14}$", ErrorMessage = "Не коректный номер ")]
    public string? PhoneNumber { get; set; }
}