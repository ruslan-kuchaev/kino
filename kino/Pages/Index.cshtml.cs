using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using kino.Data;
using kino.Models;

namespace kino.Pages;

public class IndexModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public IndexModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Movie> Movies { get; set; } = new();
    public string? SearchQuery { get; set; }
    public string? SortBy { get; set; }

    public async Task OnGetAsync(string? search, string? sortBy)
    {
        SearchQuery = search;
        SortBy = sortBy;
        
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

        Movies = sortBy switch
        {
            "rating" => movies.OrderByDescending(m => m.AverageRating).ToList(),
            "title" => movies.OrderBy(m => m.Title).ToList(),
            "year" => movies.OrderByDescending(m => m.Year).ToList(),
            _ => movies.OrderByDescending(m => m.CreatedAt).ToList()
        };
    }
}
