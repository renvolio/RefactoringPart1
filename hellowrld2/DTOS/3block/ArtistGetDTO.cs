using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class ArtistGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    // [MaxLength (2, ErrorMessage = "максимум 2 буквы")]
    public string Country { get; set; }
    public float AvgRating { get; set; }
}