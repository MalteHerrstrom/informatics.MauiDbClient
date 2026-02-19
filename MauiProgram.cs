using System.Reflection;
using Informatics.MauiDbClient.Contexts;
using Informatics.MauiDbClient.Pages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Informatics.MauiDbClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var assembly = Assembly.GetExecutingAssembly();
        const string appsettingsFileName = "Informatics.MauiDbClient.appsettings.json";
        using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
        {
            if (stream != null)
                builder.Configuration.AddJsonStream(stream);
        }

        builder.Services.AddDbContext<UniversityContext>(options =>
        {
            var connectionString = builder.Configuration.GetConnectionString("UniversityDatabase");
            options.UseSqlServer(connectionString);
        });

        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddSingleton<CalendarPage>();
        builder.Services.AddSingleton<ExercisesPage>();
        builder.Services.AddSingleton<WorkoutsPage>();
        builder.Services.AddSingleton<ProfilePage>();
        builder.Services.AddTransient<GymProgressPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<UniversityContext>();
                await Lift2LiveDatabaseInitializer.InitializeAsync(context);
            }
            catch (Exception ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"Database init failed: {ex}");
#endif
            }
        });

        return app;
    }
}
