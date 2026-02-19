namespace Informatics.MauiDbClient.Models;

public class MuscleGroup
{
    public int MuscleGroupId { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; } = new List<ExerciseMuscleGroup>();
}
