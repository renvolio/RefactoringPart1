using System.ComponentModel.DataAnnotations;

namespace hellowrld2.Models.block3_validation;

public class User
{
    public Guid Id { get; set; }
    
    public string Email { get; set; }
    
    public string PasswordHash { get; set; }
    
    public string? PhoneNumber { get; set; }
    
    public string DisplayName { get; set; }
    
    public List<SongRating> SongRatings { get; set; } = new List<SongRating>();
}