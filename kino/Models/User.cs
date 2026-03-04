using Microsoft.AspNetCore.Identity;

namespace kino.Models;

public class User : IdentityUser
{
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
}
