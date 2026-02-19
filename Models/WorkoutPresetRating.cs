namespace Informatics.MauiDbClient.Models;

public class WorkoutPresetRating
{
    public Guid UserId { get; set; }
    public string PresetKey { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime UpdatedAt { get; set; }

    public User User { get; set; } = null!;
}
