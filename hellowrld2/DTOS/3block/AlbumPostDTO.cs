using System.ComponentModel.DataAnnotations;
using hellowrld2.Models.block3_validation;
using hellowrld2.Validation;

namespace hellowrld2.DTOS._3block;

public class AlbumPostDTO
{
    public string Title { get; set; }
    [ReleaseDate]
    public DateTime ReleaseDate { get; set; }
    [StringLength(2,MinimumLength = 2, ErrorMessage = "You have to write two letters")]
    [RegularExpression(@"^[a-z][a-z]$")]
    public string Lenguage { get; set; }
    public Guid ArtistId { get; set; }
    public List<string> Genres { get; set; } = new();
}