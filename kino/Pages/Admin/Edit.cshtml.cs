using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using kino.Data;
using kino.Models;

namespace kino.Pages.Admin;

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
    public IFormFile? ImageFile { get; set; }

    public string? CurrentImagePath { get; set; }

    public class InputModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите год")]
        [Range(1900, 2100, ErrorMessage = "Год должен быть от 1900 до 2100")]
        public int Year { get; set; }

        [Required(ErrorMessage = "Введите жанр")]
        public string Genre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите описание")]
        public string Description { get; set; } = string.Empty;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Description = movie.Description
        };

        CurrentImagePath = movie.ImagePath;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var movie = await _context.Movies.FindAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        movie.Title = Input.Title;
        movie.Year = Input.Year;
        movie.Genre = Input.Genre;
        movie.Description = Input.Description;

        if (ImageFile != null)
        {
            if (!string.IsNullOrEmpty(movie.ImagePath) && movie.ImagePath.StartsWith("/uploads/"))
            {
                var oldFilePath = Path.Combine(_environment.WebRootPath, movie.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(oldFilePath))
                {
                    System.IO.File.Delete(oldFilePath);
                }
            }

            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(fileStream);
            }

            movie.ImagePath = "/uploads/" + uniqueFileName;
        }

        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
