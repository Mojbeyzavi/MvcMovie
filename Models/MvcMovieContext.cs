using Microsoft.EntityFrameworkCore;

namespace MvcMovie.Models
{
    // This class is the connection between my C# code and the database.
    public class MvcMovieContext : DbContext
    {
        // The options are passed from the Program.cs (for example: which database to use).
        public MvcMovieContext(DbContextOptions<MvcMovieContext> options)
            : base(options)
        {
        }

        // This will become a table in the database with all my Movie rows.
        public DbSet<Movie> Movies { get; set; }
    }
}
