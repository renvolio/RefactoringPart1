using hellowrld2.Models.block3_validation;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.DBContext;

public class Context_3_validation : DbContext
{
    public Context_3_validation(DbContextOptions<Context_3_validation> options)
        : base(options)
    {
        
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Song> Songs { get; set; } = null!;
    public DbSet<SongRating> SongRatings { get; set; } = null!;
    public DbSet<Album> Albums { get; set; } = null!;
    public DbSet<Artist> Artists { get; set; } = null!;
    public DbSet<Cover> Covers { get; set; } = null!;
    public DbSet<Genre> Genres { get; set; } = null!;
    public DbSet<StreamingLink> StreamigLinks { get; set; } = null!;
    
    
}