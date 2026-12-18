namespace hellowrld2.Models.block3_validation;

public class Artist
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public float AvgRating { get; set; }
    public List<Album> Albums { get; set; } = new();
    
}