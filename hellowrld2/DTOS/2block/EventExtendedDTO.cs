namespace hellowrld2.DTOS._2block;

public class EventExtendedDTO
{
    public Guid Id { get; set; }

    public string Name { get; set; }

    public string Genre { get; set; }

    public DateTime Beginning { get; set; }

    public string Venue { get; set; }

    public float BasePrice { get; set; }
    
    public float AvgRating { get; set; }

}