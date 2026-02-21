using System.ComponentModel.DataAnnotations;

namespace Mission6_Farley.Models;

public class Rating
{
    public int RatingId { get; set; }

    [Required]
    [StringLength(10)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}
