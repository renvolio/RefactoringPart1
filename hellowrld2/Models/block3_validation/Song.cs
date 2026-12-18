namespace hellowrld2.Models.block3_validation;

public class Song
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public TimeSpan Length { get; set; }
    public float AvgRating { get; set; }

    public Guid AlbumId { get; set; }
    public Album Album { get; set; }

    public List<SongRating> SongRatings { get; set; } = new();
    public List<StreamingLink> StreamingLinks { get; set; } = new();
}