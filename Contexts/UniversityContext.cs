using Informatics.MauiDbClient.Models;
using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiDbClient.Contexts;

public class UniversityContext : DbContext
{
    public UniversityContext(DbContextOptions<UniversityContext> options)
        : base(options)
    {
    }

    // Legacy lab entities
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }

    // Lift2Live entities
    public DbSet<User> Users { get; set; }
    public DbSet<Exercise> Exercises { get; set; }
    public DbSet<MuscleGroup> MuscleGroups { get; set; }
    public DbSet<ExerciseMuscleGroup> ExerciseMuscleGroups { get; set; }
    public DbSet<Workout> Workouts { get; set; }
    public DbSet<WorkoutEntry> WorkoutEntries { get; set; }
    public DbSet<WorkoutSet> WorkoutSets { get; set; }
    public DbSet<UserExerciseMax> UserExerciseMaxes { get; set; }
    public DbSet<UserExerciseProgressEntry> UserExerciseProgressEntries { get; set; }
    public DbSet<ExerciseRating> ExerciseRatings { get; set; }
    public DbSet<WorkoutPresetRating> WorkoutPresetRatings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Legacy relation
        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(x => x.UserId);
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.Username).HasMaxLength(100).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(100).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(255).IsRequired();
        });

        modelBuilder.Entity<Exercise>(e =>
        {
            e.HasKey(x => x.ExerciseId);
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<MuscleGroup>(e =>
        {
            e.HasKey(x => x.MuscleGroupId);
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<ExerciseMuscleGroup>(e =>
        {
            e.HasKey(x => new { x.ExerciseId, x.MuscleGroupId });
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.ExerciseMuscleGroups)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.MuscleGroup)
                .WithMany(x => x.ExerciseMuscleGroups)
                .HasForeignKey(x => x.MuscleGroupId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Workout>(e =>
        {
            e.HasKey(x => x.WorkoutId);
            e.Property(x => x.Title).HasMaxLength(180).IsRequired();
            e.Property(x => x.Notes).HasMaxLength(2000);
            e.Property(x => x.PresetKey).HasMaxLength(120);
            e.HasOne(x => x.User)
                .WithMany(x => x.Workouts)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutEntry>(e =>
        {
            e.HasKey(x => x.WorkoutEntryId);
            e.HasOne(x => x.Workout)
                .WithMany(x => x.Entries)
                .HasForeignKey(x => x.WorkoutId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.WorkoutEntries)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<WorkoutSet>(e =>
        {
            e.HasKey(x => x.WorkoutSetId);
            e.HasOne(x => x.WorkoutEntry)
                .WithMany(x => x.Sets)
                .HasForeignKey(x => x.WorkoutEntryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserExerciseMax>(e =>
        {
            e.HasKey(x => new { x.UserId, x.ExerciseId });
            e.HasOne(x => x.User)
                .WithMany(x => x.ExerciseMaxes)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.UserMaxes)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UserExerciseProgressEntry>(e =>
        {
            e.HasKey(x => x.EntryId);
            e.HasOne(x => x.User)
                .WithMany(x => x.ProgressEntries)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany(x => x.ProgressEntries)
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ExerciseRating>(e =>
        {
            e.HasKey(x => new { x.UserId, x.ExerciseId });
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Exercise)
                .WithMany()
                .HasForeignKey(x => x.ExerciseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<WorkoutPresetRating>(e =>
        {
            e.HasKey(x => new { x.UserId, x.PresetKey });
            e.Property(x => x.PresetKey).HasMaxLength(120);
            e.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        base.OnModelCreating(modelBuilder);
    }
}
