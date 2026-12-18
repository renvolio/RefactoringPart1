using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class ArtistPostDTO
{
    public string Name { get; set; }
    [StringLength(2,MinimumLength = 2, ErrorMessage = "You have to write two letters")]
    [RegularExpression(@"^[a-z][a-z]$")]
    public string Country { get; set; }
}