using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Models;

namespace Mission6_Farley.Data;

public class MovieContext : DbContext
{
    public MovieContext(DbContextOptions<MovieContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Rating> Ratings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rating>().HasData(
            new Rating { RatingId = 1, Name = "G" },
            new Rating { RatingId = 2, Name = "PG" },
            new Rating { RatingId = 3, Name = "PG-13" },
            new Rating { RatingId = 4, Name = "R" }
        );

        modelBuilder.Entity<Movie>().HasData(
            new Movie
            {
                MovieId = 1,
                Title = "The Shawshank Redemption",
                Year = 1994,
                Director = "Frank Darabont",
                RatingId = 4,
                Edited = false,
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
                Notes = "Mind-bending thriller"
            }
        );
    }
}
