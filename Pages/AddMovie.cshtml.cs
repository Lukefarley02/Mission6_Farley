using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;
using Mission6_Farley.Models;

namespace Mission6_Farley.Pages;

public class AddMovieModel : PageModel
{
    private readonly MovieContext _context;

    public AddMovieModel(MovieContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Movie Movie { get; set; } = default!;

    public SelectList RatingSelectList { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var ratings = await _context.Ratings.ToListAsync();
        RatingSelectList = new SelectList(ratings, "RatingId", "Name");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            var ratings = await _context.Ratings.ToListAsync();
            RatingSelectList = new SelectList(ratings, "RatingId", "Name");
            return Page();
        }

        _context.Movies.Add(Movie);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Movie '{Movie.Title}' added successfully!";
        return RedirectToPage();
    }
}
