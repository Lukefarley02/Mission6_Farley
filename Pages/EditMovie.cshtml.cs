using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;
using Mission6_Farley.Models;

namespace Mission6_Farley.Pages;

/// <summary>
/// PAGE MODEL (Controller): Handles editing existing movies
/// </summary>
public class EditMovieModel : PageModel
{
    // Database context for data access
    private readonly MovieContext _context;

    // Constructor with dependency injection
    public EditMovieModel(MovieContext context)
    {
        _context = context;
    }

    // Bound property - automatically populated from form POST
    [BindProperty]
    public Movie Movie { get; set; } = default!;

    // SelectList for rating dropdown options
    public SelectList RatingOptions { get; set; } = default!;

    /// <summary>
    /// GET handler: Loads existing movie data for editing
    /// </summary>
    /// <param name="id">MovieId to edit</param>
    public async Task<IActionResult> OnGetAsync(int? id)
    {
        // Validate that ID was provided
        if (id == null)
        {
            return NotFound();
        }

        // Fetch movie from database
        var movie = await _context.Movies.FirstOrDefaultAsync(m => m.MovieId == id);

        // Check if movie exists
        if (movie == null)
        {
            return NotFound();
        }

        // Set movie data for form
        Movie = movie;

        // Load rating options for dropdown
        await LoadRatingsAsync();

        return Page();
    }

    /// <summary>
    /// POST handler: Saves updated movie data
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        // Check if model validation passed
        if (!ModelState.IsValid)
        {
            // Reload ratings if validation failed
            await LoadRatingsAsync();
            return Page();
        }

        // Mark movie entity as modified
        _context.Attach(Movie).State = EntityState.Modified;

        try
        {
            // Save changes to database
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Handle case where movie was deleted by another user
            if (!MovieExists(Movie.MovieId))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        // Redirect to view movies page after successful update
        return RedirectToPage("./ViewMovies");
    }

    /// <summary>
    /// Helper method: Checks if a movie exists in the database
    /// </summary>
    private bool MovieExists(int id)
    {
        return _context.Movies.Any(e => e.MovieId == id);
    }

    /// <summary>
    /// Helper method: Loads rating options from database
    /// </summary>
    private async Task LoadRatingsAsync()
    {
        var ratings = await _context.Ratings.ToListAsync();
        RatingOptions = new SelectList(ratings, "RatingId", "Name");
    }
}
