using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;
using Mission6_Farley.Models;

namespace Mission6_Farley.Pages;

/// <summary>
/// PAGE MODEL (Controller): Handles adding new movies to the collection
/// </summary>
public class AddMovieModel : PageModel
{
    // Database context for data access
    private readonly MovieContext _context;

    // Constructor with dependency injection
    public AddMovieModel(MovieContext context)
    {
        _context = context;
    }

    // Bound property - automatically populated from form POST
    [BindProperty]
    public Movie Movie { get; set; } = default!;

    // SelectList for rating dropdown options
    public SelectList RatingSelectList { get; set; } = default!;

    /// <summary>
    /// GET handler: Initializes the add movie form
    /// Loads rating options for dropdown
    /// </summary>
    public async Task OnGetAsync()
    {
        // Load all ratings from database for dropdown
        var ratings = await _context.Ratings.ToListAsync();
        RatingSelectList = new SelectList(ratings, "RatingId", "Name");
    }

    /// <summary>
    /// POST handler: Processes new movie submission
    /// Validates and saves movie to database
    /// </summary>
    public async Task<IActionResult> OnPostAsync()
    {
        // Check if model validation passed
        if (!ModelState.IsValid)
        {
            // Reload ratings if validation failed
            var ratings = await _context.Ratings.ToListAsync();
            RatingSelectList = new SelectList(ratings, "RatingId", "Name");
            return Page();
        }

        // Add new movie to database
        _context.Movies.Add(Movie);
        await _context.SaveChangesAsync();

        // Set success message using TempData (survives redirect)
        TempData["SuccessMessage"] = $"Movie '{Movie.Title}' added successfully!";

        // Redirect to same page (PRG pattern - Post-Redirect-Get)
        return RedirectToPage();
    }
}
