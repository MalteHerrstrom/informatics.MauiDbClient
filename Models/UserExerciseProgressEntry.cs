namespace Informatics.MauiDbClient.Models;

public class UserExerciseProgressEntry
{
    public Guid EntryId { get; set; }
    public Guid UserId { get; set; }
    public int ExerciseId { get; set; }
    public DateTime Date { get; set; }
    public double OneRmKg { get; set; }

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
