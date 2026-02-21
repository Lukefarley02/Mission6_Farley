using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Models;

namespace Mission6_Farley.Data;

/// <summary>
/// DATA CONTEXT: Database context for movie collection
/// Manages database connections and entity configurations
/// </summary>
public class MovieContext : DbContext
{
    // Constructor - accepts options for database configuration
    public MovieContext(DbContextOptions<MovieContext> options) : base(options)
    {
    }

    // DbSet representing the Movies table
    public DbSet<Movie> Movies { get; set; }

    // DbSet representing the Ratings table
    public DbSet<Rating> Ratings { get; set; }

    /// <summary>
    /// Configure model relationships and seed initial data
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed initial rating data (G, PG, PG-13, R)
        modelBuilder.Entity<Rating>().HasData(
            new Rating { RatingId = 1, Name = "G" },
            new Rating { RatingId = 2, Name = "PG" },
            new Rating { RatingId = 3, Name = "PG-13" },
            new Rating { RatingId = 4, Name = "R" }
        );

        // Seed sample movie data for demonstration
        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                MovieId = 1,
                Title = "The Shawshank Redemption",
                Year = 1994,
                Director = "Frank Darabont",
                RatingId = 4,
                Edited = false,
                CopiedToPlex = true,
                Notes = "Classic prison drama"
            },
            new Movie
            {
                MovieId = 2,
                Title = "The Lord of the Rings: The Return of the King",
                Year = 2003,
                Director = "Peter Jackson",
                RatingId = 3,
                Edited = false,
                CopiedToPlex = true,
                Notes = "Epic fantasy conclusion"
            },
            new Movie
            {
                MovieId = 3,
                Title = "Inception",
                Year = 2010,
                Director = "Christopher Nolan",
                RatingId = 3,
                Edited = false,
                CopiedToPlex = true,
                Notes = "Mind-bending thriller"
            }
        );
    }
}
