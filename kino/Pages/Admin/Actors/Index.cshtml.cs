using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using kino.Data;
using kino.Models;

namespace kino.Pages.Admin.Actors;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Actor> Actors { get; set; } = new();

    public async Task OnGetAsync()
    {
        Actors = await _context.Actors
            .Include(a => a.MovieActors)
            .OrderBy(a => a.Name)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var actor = await _context.Actors.FindAsync(id);
        if (actor != null)
        {
            if (!string.IsNullOrEmpty(actor.PhotoPath) && actor.PhotoPath.StartsWith("/uploads/"))
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", actor.PhotoPath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            _context.Actors.Remove(actor);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage();
    }
}
