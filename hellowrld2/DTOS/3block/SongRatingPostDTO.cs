using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class SongRatingPostDTO
{
    [Range(0.0, 10.0, ErrorMessage = "from 0 to 10")]
    public float Rating { get; set; }

    public Guid SongId { get; set; }
    public Guid? UserId { get; set; }
}