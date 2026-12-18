using hellowrld2.DBContext;
using hellowrld2.DTOS._3block;
using Microsoft.EntityFrameworkCore;
namespace hellowrld2.Services._3block_validation;

public interface ISongService
{
    Task<IEnumerable<SongGetDTO>> GetSongs();
}
public class SongService : ISongService
{
    private readonly Context_3_validation _context;

    public SongService(Context_3_validation context)
    {
        _context = context;
    }

    public async  Task<IEnumerable<SongGetDTO>> GetSongs()
    {
        var x =   _context.Songs.Select(p => new SongGetDTO()
        {
            Id = p.Id,
            Name = p.Name,
            Length = p.Length,
            AvgRating = p.AvgRating,
            AlbumId = p.AlbumId,
            StreamingLinks = p.StreamingLinks
        });
        return await x.ToListAsync();
    }
}