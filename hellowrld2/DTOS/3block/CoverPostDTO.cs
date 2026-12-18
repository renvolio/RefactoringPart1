using System.ComponentModel.DataAnnotations;

namespace hellowrld2.DTOS._3block;

public class CoverPostDTO
{
    [Key]
    public Guid AlbumId { get; set; }
    [RegularExpression(@"^(image/jpeg|image/png)$", ErrorMessage = "image/jpeg|image/png, write like this"), ]
    public string MediaType { get; set; }
    
    public Byte[] Data { get; set; }
}