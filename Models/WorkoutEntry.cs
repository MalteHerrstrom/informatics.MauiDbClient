namespace Informatics.MauiDbClient.Models;

public class WorkoutEntry
{
    public Guid WorkoutEntryId { get; set; }
    public Guid WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public bool IsCompleted { get; set; }

    public Workout Workout { get; set; } = null!;
    public Exercise Exercise { get; set; } = null!;
    public ICollection<WorkoutSet> Sets { get; set; } = new List<WorkoutSet>();
}
