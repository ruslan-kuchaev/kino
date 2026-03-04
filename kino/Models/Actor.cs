namespace kino.Models;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? PhotoPath { get; set; }
    public string Biography { get; set; } = string.Empty;
    public DateTime? BirthDate { get; set; }
    
    public ICollection<MovieActor> MovieActors { get; set; } = new List<MovieActor>();
}
