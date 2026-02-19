namespace Informatics.MauiDbClient.Models;

public class Exercise
{
    public int ExerciseId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<WorkoutEntry> WorkoutEntries { get; set; } = new List<WorkoutEntry>();
    public ICollection<UserExerciseMax> UserMaxes { get; set; } = new List<UserExerciseMax>();
    public ICollection<UserExerciseProgressEntry> ProgressEntries { get; set; } = new List<UserExerciseProgressEntry>();
    public ICollection<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; } = new List<ExerciseMuscleGroup>();
}
