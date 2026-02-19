namespace Informatics.MauiDbClient.Models;

public class User
{
    public Guid UserId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public double? WeightKg { get; set; }
    public int? HeightCm { get; set; }
    public int? Age { get; set; }

    public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
    public ICollection<UserExerciseMax> ExerciseMaxes { get; set; } = new List<UserExerciseMax>();
    public ICollection<UserExerciseProgressEntry> ProgressEntries { get; set; } = new List<UserExerciseProgressEntry>();
}
