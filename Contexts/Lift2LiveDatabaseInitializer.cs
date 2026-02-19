using Microsoft.EntityFrameworkCore;

namespace Informatics.MauiDbClient.Contexts;

public static class Lift2LiveDatabaseInitializer
{
    public static async Task InitializeAsync(UniversityContext context)
    {
        // Uses explicit SQL so it works against an existing SQL Server database without migrations.
        var sql = @"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        UserId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Username NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(255) NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        WeightKg FLOAT NULL,
        HeightCm INT NULL,
        Age INT NULL
    );
    CREATE UNIQUE INDEX UX_Users_Username ON dbo.Users(Username);
END;

IF OBJECT_ID(N'dbo.Exercises', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Exercises (
        ExerciseId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(120) NOT NULL
    );
    CREATE UNIQUE INDEX UX_Exercises_Name ON dbo.Exercises(Name);
END;

IF OBJECT_ID(N'dbo.UserExerciseMaxes', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserExerciseMaxes (
        UserId UNIQUEIDENTIFIER NOT NULL,
        ExerciseId INT NOT NULL,
        OneRmKg FLOAT NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,
        CONSTRAINT PK_UserExerciseMaxes PRIMARY KEY (UserId, ExerciseId),
        CONSTRAINT FK_UserExerciseMaxes_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
        CONSTRAINT FK_UserExerciseMaxes_Exercises FOREIGN KEY (ExerciseId) REFERENCES dbo.Exercises(ExerciseId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.MuscleGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MuscleGroups (
        MuscleGroupId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL
    );
    CREATE UNIQUE INDEX UX_MuscleGroups_Name ON dbo.MuscleGroups(Name);
END;

IF OBJECT_ID(N'dbo.ExerciseMuscleGroups', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExerciseMuscleGroups (
        ExerciseId INT NOT NULL,
        MuscleGroupId INT NOT NULL,
        CONSTRAINT PK_ExerciseMuscleGroups PRIMARY KEY (ExerciseId, MuscleGroupId),
        CONSTRAINT FK_ExerciseMuscleGroups_Exercises FOREIGN KEY (ExerciseId) REFERENCES dbo.Exercises(ExerciseId) ON DELETE CASCADE,
        CONSTRAINT FK_ExerciseMuscleGroups_MuscleGroups FOREIGN KEY (MuscleGroupId) REFERENCES dbo.MuscleGroups(MuscleGroupId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.Workouts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Workouts (
        WorkoutId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        UserId UNIQUEIDENTIFIER NOT NULL,
        [Date] DATETIME2 NOT NULL,
        Title NVARCHAR(180) NOT NULL,
        Notes NVARCHAR(2000) NOT NULL,
        IsCompleted BIT NOT NULL,
        PresetKey NVARCHAR(120) NULL,
        CONSTRAINT FK_Workouts_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.WorkoutEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkoutEntries (
        WorkoutEntryId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        WorkoutId UNIQUEIDENTIFIER NOT NULL,
        ExerciseId INT NOT NULL,
        IsCompleted BIT NOT NULL,
        CONSTRAINT FK_WorkoutEntries_Workouts FOREIGN KEY (WorkoutId) REFERENCES dbo.Workouts(WorkoutId) ON DELETE CASCADE,
        CONSTRAINT FK_WorkoutEntries_Exercises FOREIGN KEY (ExerciseId) REFERENCES dbo.Exercises(ExerciseId)
    );
END;

IF OBJECT_ID(N'dbo.WorkoutSets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkoutSets (
        WorkoutSetId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        WorkoutEntryId UNIQUEIDENTIFIER NOT NULL,
        SetNo INT NOT NULL,
        Reps INT NOT NULL,
        WeightKg FLOAT NOT NULL,
        CONSTRAINT FK_WorkoutSets_WorkoutEntries FOREIGN KEY (WorkoutEntryId) REFERENCES dbo.WorkoutEntries(WorkoutEntryId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.UserExerciseProgressEntries', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.UserExerciseProgressEntries (
        EntryId UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        UserId UNIQUEIDENTIFIER NOT NULL,
        ExerciseId INT NOT NULL,
        [Date] DATETIME2 NOT NULL,
        OneRmKg FLOAT NOT NULL,
        CONSTRAINT FK_UserExerciseProgressEntries_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
        CONSTRAINT FK_UserExerciseProgressEntries_Exercises FOREIGN KEY (ExerciseId) REFERENCES dbo.Exercises(ExerciseId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.ExerciseRatings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExerciseRatings (
        UserId UNIQUEIDENTIFIER NOT NULL,
        ExerciseId INT NOT NULL,
        Rating INT NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,
        CONSTRAINT PK_ExerciseRatings PRIMARY KEY (UserId, ExerciseId),
        CONSTRAINT FK_ExerciseRatings_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
        CONSTRAINT FK_ExerciseRatings_Exercises FOREIGN KEY (ExerciseId) REFERENCES dbo.Exercises(ExerciseId) ON DELETE CASCADE
    );
END;

IF OBJECT_ID(N'dbo.WorkoutPresetRatings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.WorkoutPresetRatings (
        UserId UNIQUEIDENTIFIER NOT NULL,
        PresetKey NVARCHAR(120) NOT NULL,
        Rating INT NOT NULL,
        UpdatedAt DATETIME2 NOT NULL,
        CONSTRAINT PK_WorkoutPresetRatings PRIMARY KEY (UserId, PresetKey),
        CONSTRAINT FK_WorkoutPresetRatings_Users FOREIGN KEY (UserId) REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
END;

DECLARE @BenchPressExerciseId INT;
SELECT @BenchPressExerciseId = ExerciseId FROM dbo.Exercises WHERE Name = N'Bench Press';
IF @BenchPressExerciseId IS NULL
BEGIN
    INSERT INTO dbo.Exercises (Name) VALUES (N'Bench Press');
    SET @BenchPressExerciseId = SCOPE_IDENTITY();
END;

DECLARE @MalteUserId UNIQUEIDENTIFIER;
SELECT @MalteUserId = UserId FROM dbo.Users WHERE Username = N'Malte';
IF @MalteUserId IS NULL
BEGIN
    SET @MalteUserId = NEWID();
    INSERT INTO dbo.Users (UserId, FirstName, LastName, Username, PasswordHash, CreatedAt, WeightKg, HeightCm, Age)
    VALUES (@MalteUserId, N'Malte', N'Malte', N'Malte', N'Malte123', SYSUTCDATETIME(), 100, 180, 25);
END
ELSE
BEGIN
    UPDATE dbo.Users
    SET PasswordHash = N'Malte123', FirstName = N'Malte', LastName = N'Malte'
    WHERE UserId = @MalteUserId;
END;

MERGE dbo.UserExerciseMaxes AS target
USING (
    SELECT @MalteUserId AS UserId, @BenchPressExerciseId AS ExerciseId, CAST(100.0 AS FLOAT) AS OneRmKg, SYSUTCDATETIME() AS UpdatedAt
) AS src
ON target.UserId = src.UserId AND target.ExerciseId = src.ExerciseId
WHEN MATCHED THEN
    UPDATE SET OneRmKg = src.OneRmKg, UpdatedAt = src.UpdatedAt
WHEN NOT MATCHED THEN
    INSERT (UserId, ExerciseId, OneRmKg, UpdatedAt)
    VALUES (src.UserId, src.ExerciseId, src.OneRmKg, src.UpdatedAt);
";

        await context.Database.ExecuteSqlRawAsync(sql);
    }
}
