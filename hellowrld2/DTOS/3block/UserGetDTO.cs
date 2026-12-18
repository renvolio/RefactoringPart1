namespace hellowrld2.DTOS._3block;

public class UserGetDTO
{
    public Guid Id { get; set; }
    
    public string Email { get; set; }

    public string DisplayName { get; set; }

    public string? PhoneNumber { get; set; }
}