using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;
using Mission6_Farley.Models;

namespace Mission6_Farley.Pages;

/// <summary>
/// PAGE MODEL (Controller): Handles viewing and deleting movies
/// Acts as the controller in Razor Pages MVVM pattern
/// </summary>
public class ViewMoviesModel : PageModel
{
    // Database context for data access
    private readonly MovieContext _context;

    // Constructor with dependency injection
    public ViewMoviesModel(MovieContext context)
    {
        _context = context;
    }

    // Property to hold the list of movies (ViewModel data)
    public IList<Movie> Movies { get; set; } = default!;

    /// <summary>
    /// GET handler: Retrieves all movies from database
    /// Includes related Rating data for display
    /// </summary>
    public async Task OnGetAsync()
    {
        // Fetch movies with related rating information, ordered by title
        Movies = await _context.Movies
            .Include(m => m.Rating)
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    /// <summary>
    /// POST handler: Deletes a movie from the collection
    /// </summary>
    /// <param name="id">MovieId to delete</param>
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        // Find the movie by ID
        var movie = await _context.Movies.FindAsync(id);

        // If movie exists, remove it from database
        if (movie != null)
        {
            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();
        }

        // Redirect back to the same page to refresh the list
        return RedirectToPage();
    }
}
