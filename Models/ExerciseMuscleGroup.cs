namespace Informatics.MauiDbClient.Models;

public class ExerciseMuscleGroup
{
    public int ExerciseId { get; set; }
    public int MuscleGroupId { get; set; }

    public Exercise Exercise { get; set; } = null!;
    public MuscleGroup MuscleGroup { get; set; } = null!;
}
