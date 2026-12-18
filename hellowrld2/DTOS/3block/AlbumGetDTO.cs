using hellowrld2.Models.block3_validation;

namespace hellowrld2.DTOS._3block;

public class AlbumGetDTO
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Lenguage { get; set; }
    public float AvgRating { get; set; }

    public Guid ArtistId { get; set; }

    public List<Genre> Genres { get; set; } = new();
}