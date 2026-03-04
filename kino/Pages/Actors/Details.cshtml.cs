using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using kino.Data;
using kino.Models;

namespace kino.Pages.Actors;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Actor Actor { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var actor = await _context.Actors
            .Include(a => a.MovieActors)
                .ThenInclude(ma => ma.Movie)
                    .ThenInclude(m => m.Ratings)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (actor == null)
        {
            return NotFound();
        }

        Actor = actor;
        return Page();
    }
}
