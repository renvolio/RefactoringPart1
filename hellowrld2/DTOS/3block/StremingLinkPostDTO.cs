using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class StremingLinkPostDTO
{
    [Url] public string Link { get; set; }
    public Guid SongId { get; set; }
}