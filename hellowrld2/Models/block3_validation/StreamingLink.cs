using System.ComponentModel.DataAnnotations;

namespace hellowrld2.Models.block3_validation;

public class StreamingLink
{
    [Key] public string Link { get; set; }
    public Guid SongId { get; set; }
    public Song Song { get; set; }
}