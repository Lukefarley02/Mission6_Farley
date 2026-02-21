using System.ComponentModel.DataAnnotations;

namespace Mission6_Farley.Models;

/// <summary>
/// MODEL: Represents a movie rating (G, PG, PG-13, R, etc.)
/// </summary>
public class Rating
{
    // Primary key for the rating
    public int RatingId { get; set; }

    // Rating name (e.g., "G", "PG", "PG-13", "R")
    [Required]
    [StringLength(10)]
    public string Name { get; set; } = string.Empty;

    // Navigation property - collection of movies with this rating
    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
