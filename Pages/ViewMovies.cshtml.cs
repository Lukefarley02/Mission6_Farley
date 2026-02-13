using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Mission6_Farley.Data;
using Mission6_Farley.Models;

namespace Mission6_Farley.Pages;

public class ViewMoviesModel : PageModel
{
    private readonly MovieContext _context;

    public ViewMoviesModel(MovieContext context)
    {
        _context = context;
    }

    public IList<Movie> Movies { get; set; } = default!;

    public async Task OnGetAsync()
    {
        Movies = await _context.Movies
            .Include(m => m.Rating)
            .OrderBy(m => m.Title)
            .ToListAsync();
    }
}
