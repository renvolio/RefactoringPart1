using hellowrld2.DTOS;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Models;

public class Context : DbContext
{
   
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }
    public DbSet <StudentModel> Students { get; set; }
}