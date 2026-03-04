using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using kino.Data;
using kino.Models;

namespace kino.Pages.Api;

public class MoviesModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public MoviesModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> OnGetAsync(string? search, string? sortBy)
    {
        var query = _context.Movies
            .Include(m => m.Ratings)
            .AsQueryable();

        var movies = await query.ToListAsync();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            movies = movies.Where(m => 
                m.Title.ToLower().Contains(searchLower) || 
                m.Genre.ToLower().Contains(searchLower) || 
                m.Description.ToLower().Contains(searchLower))
                .ToList();
        }

        movies = sortBy switch
        {
            "rating" => movies.OrderByDescending(m => m.AverageRating).ToList(),
            "title" => movies.OrderBy(m => m.Title).ToList(),
            "year" => movies.OrderByDescending(m => m.Year).ToList(),
            _ => movies.OrderByDescending(m => m.CreatedAt).ToList()
        };

        var result = movies.Select(m => new
        {
            id = m.Id,
            title = m.Title,
            year = m.Year,
            genre = m.Genre,
            imagePath = m.ImagePath,
            averageRating = m.AverageRating
        });

        return new JsonResult(result);
    }
}
