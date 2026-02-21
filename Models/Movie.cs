using System.ComponentModel.DataAnnotations;

namespace Mission6_Farley.Models;

/// <summary>
/// MODEL: Represents a movie entity in Joel's film collection
/// Contains all movie properties with validation attributes
/// </summary>
public class Movie
{
    // Primary key for the movie
    public int MovieId { get; set; }

    // Movie title - required field with max length of 100 characters
    [Required(ErrorMessage = "Title is required")]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    // Release year - must be 1888 or later (first motion picture year)
    [Required(ErrorMessage = "Year is required")]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later")]
    public int Year { get; set; }

    // Director's name - required field
    [Required]
    [StringLength(100)]
    public string Director { get; set; } = string.Empty;

    // Foreign key to Rating table
    [Required]
    public int RatingId { get; set; }

    // Navigation property to Rating entity
    public Rating? Rating { get; set; }

    // Indicates if the movie has been edited for content
    [Required(ErrorMessage = "Edited field is required")]
    public bool Edited { get; set; }

    // Indicates if the movie has been added to Plex media server
    [Required(ErrorMessage = "Copied to Plex field is required")]
    public bool CopiedToPlex { get; set; }

    // Optional: tracks who currently has the movie
    [StringLength(100)]
    public string? LentTo { get; set; }

    // Optional: brief notes about the movie (max 25 characters)
    [StringLength(25)]
    public string? Notes { get; set; }
}
