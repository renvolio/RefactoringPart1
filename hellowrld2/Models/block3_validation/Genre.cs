using System.ComponentModel.DataAnnotations;

namespace hellowrld2.Models.block3_validation;

public class Genre
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    public List<Album> Albums { get; set; } = new();
}