using hellowrld2.Models.block3_validation;

namespace hellowrld2.DTOS._3block;

public class SongGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public TimeSpan Length { get; set; }
    public float AvgRating { get; set; }

    public Guid AlbumId { get; set; }
    public List<StreamingLink> StreamingLinks { get; set; } = new();
}