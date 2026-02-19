namespace Informatics.MauiDbClient.Models;

public class Workout
{
    public Guid WorkoutId { get; set; }
    public Guid UserId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public string? PresetKey { get; set; }

    public User User { get; set; } = null!;
    public ICollection<WorkoutEntry> Entries { get; set; } = new List<WorkoutEntry>();
}
