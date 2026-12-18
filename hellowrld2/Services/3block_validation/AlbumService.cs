// using hellowrld2.DBContext;
// using hellowrld2.DTOS._3block;
// using hellowrld2.Models.block3_validation;
// using Microsoft.EntityFrameworkCore;
//
// namespace hellowrld2.Services._3block_validation;
//
// public interface IAlbumService
// {
//     Task<IEnumerable<AlbumGetDTO>> GetAlbums();
//     Task<object?> PostAlbum(AlbumPostDTO albumPostDto);
// }
//
// public class AlbumService : IAlbumService
// {
//     private readonly Context_3_validation _context;
//
//     public AlbumService(Context_3_validation context)
//     {
//         _context = context;
//     }
//
//     public async Task<IEnumerable<AlbumGetDTO>> GetAlbums()
//     {
//         var x = _context.Albums.Select(p => new AlbumGetDTO()
//         {
//             Id = p.Id,
//             Title = p.Title,
//             ReleaseDate = p.ReleaseDate,
//             Lenguage = p.Lenguage,
//             AvgRating = p.AvgRating,
//             ArtistId = p.ArtistId,
//             Genres = p.Genres
//         });
//         return await x.ToListAsync();
//     }
//
//     public async Task<object?> PostAlbum(AlbumPostDTO albumPostDto)
//     {
//         if (!await _context.Artists.AnyAsync(a => a.Id == albumPostDto.ArtistId))
//         {
//             return null;
//         }
//   
//         var curAlbum = new Album()
//         {
//             ArtistId = albumPostDto.ArtistId,
//             ReleaseDate = albumPostDto.ReleaseDate,
//             Lenguage = albumPostDto.Lenguage,
//             Title = albumPostDto.Title,
//             AvgRating = 
//         };
//
//         var x = await _context.Songs.Where(song => song.AvgRating.Any()).AverageAsync(song => song.AvgRating);
//
//         foreach (var genreString in albumPostDto.Genres.Distinct())
//         {
//             // чеквет есть ли такой жанр
//             var genreFromDB = await _context.Genres.FirstOrDefaultAsync(p => p.Name == genreString);
//             // если этот жанр, он существует. 
//
//             if (genreFromDB != null)
//             {
//                 curAlbum.Genres.Add(genreFromDB);
//             }
//             // если у нас этот жанр не существует.
//
//             else
//             {
//                 var g = new Genre()
//                 {
//                     Name = genreString
//                 };
//
//                 _context.Genres.Add(g);
//                 curAlbum.Genres.Add(g);
//             }
//         }
//
//         _context.Albums.Add(curAlbum);
//         await _context.SaveChangesAsync();
//
//         return new { Id = curAlbum.Id };
//     }
// }