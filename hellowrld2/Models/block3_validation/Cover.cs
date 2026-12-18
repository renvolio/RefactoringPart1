using System.ComponentModel.DataAnnotations;

namespace hellowrld2.Models.block3_validation;

public class Cover
{
    [Key]
    public Guid AlbumId { get; set; }
    public string MediaType { get; set; }
    public Byte[] Data { get; set; }
    
   
    public Album Album { get; set; }
}