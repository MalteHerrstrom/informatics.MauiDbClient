namespace Informatics.MauiDbClient.Models;

public class UserExerciseMax
{
    public Guid UserId { get; set; }
    public int ExerciseId { get; set; }
    public double OneRmKg { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
