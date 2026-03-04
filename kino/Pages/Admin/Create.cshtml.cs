using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using kino.Data;
using kino.Models;

namespace kino.Pages.Admin;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public CreateModel(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        _context = context;
        _environment = environment;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty]
    public IFormFile? ImageFile { get; set; }

    public class InputModel
    {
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

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var movie = new Movie
        {
            Title = Input.Title,
            Year = Input.Year,
            Genre = Input.Genre,
            Description = Input.Description
        };

        if (ImageFile != null)
        {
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

        _context.Movies.Add(movie);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Index");
    }
}
