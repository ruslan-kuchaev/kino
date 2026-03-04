namespace kino.Models;

public class Rating
{
    public int Id { get; set; }
    public int Score { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;
    
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = null!;
}
