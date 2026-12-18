using hellowrld2.DBContext;
using hellowrld2.DTOS._3block;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services._3block_validation;

public interface IArtistService
{
    Task<IEnumerable<ArtistGetDTO>> GetArtists();
}

public class ArtistService : IArtistService
{
    private readonly Context_3_validation _context;

    public ArtistService(Context_3_validation context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ArtistGetDTO>> GetArtists()
    {
      var x =   _context.Artists.Select(p => new ArtistGetDTO()
        {
            Id = p.Id,
            Name = p.Name,
            Country = p.Country,
            AvgRating = p.AvgRating
        });
        return await x.ToListAsync();
    }
}