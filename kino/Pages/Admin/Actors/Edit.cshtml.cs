using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using kino.Data;
using kino.Models;

namespace kino.Pages.Admin.Actors;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public EditModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty]
    public IFormFile? PhotoFile { get; set; }

    [BindProperty]
    public List<MovieRoleInput> MovieRoles { get; set; } = new();

    public string? CurrentPhotoPath { get; set; }
    public List<SelectListItem> AvailableMovies { get; set; } = new();

    public class InputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите имя")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите биографию")]
        public string Biography { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }
    }

    public class MovieRoleInput
    {
        public int MovieId { get; set; }
        public string Role { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var actor = await _context.Actors
            .Include(a => a.MovieActors)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (actor == null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Id = actor.Id,
            Name = actor.Name,
            Biography = actor.Biography,
            BirthDate = actor.BirthDate
        };

        CurrentPhotoPath = actor.PhotoPath;

        var allMovies = await _context.Movies.OrderBy(m => m.Title).ToListAsync();
        
        MovieRoles = allMovies.Select(m =>
        {
            var existingRole = actor.MovieActors.FirstOrDefault(ma => ma.MovieId == m.Id);
            return new MovieRoleInput
            {
                MovieId = m.Id,
                Role = existingRole?.Role ?? "",
                IsSelected = existingRole != null
            };
        }).ToList();

        AvailableMovies = allMovies.Select(m => new SelectListItem
        {
            Value = m.Id.ToString(),
            Text = m.Title
        }).ToList();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var actor = await _context.Actors
            .Include(a => a.MovieActors)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (actor == null)
        {
            return NotFound();
        }

        actor.Name = Input.Name;
        actor.Biography = Input.Biography;
        actor.BirthDate = Input.BirthDate;

        if (PhotoFile != null)
        {
            if (!string.IsNullOrEmpty(actor.PhotoPath) && actor.PhotoPath.StartsWith("/uploads/"))
            {
                var oldFilePath = Path.Combine(_environment.WebRootPath, actor.PhotoPath.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(PhotoFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await PhotoFile.CopyToAsync(fileStream);
            }

            actor.PhotoPath = "/uploads/" + uniqueFileName;
        }

        _context.MovieActors.RemoveRange(actor.MovieActors);

        foreach (var movieRole in MovieRoles.Where(mr => mr.IsSelected && !string.IsNullOrWhiteSpace(mr.Role)))
        {
            _context.MovieActors.Add(new MovieActor
            {
                ActorId = actor.Id,
                MovieId = movieRole.MovieId,
                Role = movieRole.Role
            });
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Actors/Index");
    }
}
