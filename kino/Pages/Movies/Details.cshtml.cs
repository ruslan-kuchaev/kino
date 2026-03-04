using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using kino.Data;
using kino.Models;

namespace kino.Pages.Movies;

public class DetailsModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public DetailsModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public Movie Movie { get; set; } = null!;
    public int? UserRating { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await _context.Movies
            .Include(m => m.Ratings)
            .Include(m => m.Reviews)
                .ThenInclude(r => r.User)
            .Include(m => m.MovieActors)
                .ThenInclude(ma => ma.Actor)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (movie == null)
        {
            return NotFound();
        }

        Movie = movie;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _context.Users.First(u => u.UserName == User.Identity.Name).Id;
            var rating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.MovieId == id && r.UserId == userId);
            UserRating = rating?.Score;
        }

        return Page();
    }

    public async Task<IActionResult> OnPostRateAsync(int movieId, int score)
    {
        if (!User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Account/Login");
        }

        var userId = _context.Users.First(u => u.UserName == User.Identity.Name).Id;
        var rating = await _context.Ratings
            .FirstOrDefaultAsync(r => r.MovieId == movieId && r.UserId == userId);

        if (rating == null)
        {
            rating = new Rating
            {
                MovieId = movieId,
                UserId = userId,
                Score = score
            };
            _context.Ratings.Add(rating);
        }
        else
        {
            rating.Score = score;
        }

        await _context.SaveChangesAsync();
        return RedirectToPage(new { id = movieId });
    }

    public async Task<IActionResult> OnPostAddReviewAsync(int movieId, string content)
    {
        if (!User.Identity?.IsAuthenticated == true)
        {
            return RedirectToPage("/Account/Login");
        }

        var userId = _context.Users.First(u => u.UserName == User.Identity.Name).Id;

        var review = new Review
        {
            MovieId = movieId,
            UserId = userId,
            Content = content
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return RedirectToPage(new { id = movieId });
    }

    public async Task<IActionResult> OnPostDeleteReviewAsync(int reviewId)
    {
        if (!User.IsInRole("Admin"))
        {
            return Forbid();
        }

        var review = await _context.Reviews.FindAsync(reviewId);
        if (review != null)
        {
            var movieId = review.MovieId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            return RedirectToPage(new { id = movieId });
        }

        return NotFound();
    }
}
