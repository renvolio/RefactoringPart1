using System.ComponentModel.DataAnnotations;

namespace hellowrld2.Models.block3_validation;

public class SongRating
{
    public Guid Id { get; set; }
    public float Rating { get; set; }
    
    
    public Guid SongId { get; set; }
    public Song Song { get; set; }
    
    public Guid? UserId { get; set; }
    public User User { get; set; }
}