namespace Informatics.MauiDbClient.Models;

public class WorkoutSet
{
    public Guid WorkoutSetId { get; set; }
    public Guid WorkoutEntryId { get; set; }
    public int SetNo { get; set; }
    public int Reps { get; set; }
    public double WeightKg { get; set; }

    public WorkoutEntry WorkoutEntry { get; set; } = null!;
}
