using System.ComponentModel.DataAnnotations;

namespace Mission6_Farley.Models;

public class Movie
{
    public int MovieId { get; set; }

    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public int Year { get; set; }

    [Required]
    [StringLength(100)]
    public string Director { get; set; } = string.Empty;

    [Required]
    public int RatingId { get; set; }
    public Rating? Rating { get; set; }

    public bool Edited { get; set; }

    [StringLength(100)]
    public string? LentTo { get; set; }

    [StringLength(25)]
    public string? Notes { get; set; }
}
