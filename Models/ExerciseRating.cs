namespace Informatics.MauiDbClient.Models;

public class ExerciseRating
{
    public Guid UserId { get; set; }
    public int ExerciseId { get; set; }
    public int Rating { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
}
