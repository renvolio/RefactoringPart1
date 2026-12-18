namespace hellowrld2.Models.block3_validation;

public class Album
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime ReleaseDate { get; set; }
    public string Lenguage { get; set; }
    public float AvgRating { get; set; }
    
    public Guid  ArtistId { get; set; }
    public Artist Artist { get; set; }
    
     public Cover Cover { get; set; }

     public List<Genre> Genres { get; set; } = new();
}