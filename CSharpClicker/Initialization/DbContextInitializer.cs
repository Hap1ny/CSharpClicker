using CSharpClicker.Infrastructure.Implementations;
using Microsoft.EntityFrameworkCore;

namespace CSharpClicker.Initialization;

public static class DbContextInitializer
{
    public static void InitializeDbContext(IServiceCollection services)
    {
        var dbFilePath = GetPathToDatabaseFile();

        services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source="));
    }

    public static void InitializeDataBase(AppDbContext dbContext)
    {
        dbContext.Database.Migrate();
    }

    public static string GetPathToDatabaseFile()
    {
        var pathToLocalApplicationData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        var dbFilePath = Path.Combine(pathToLocalApplicationData, "CSharpClicker", "CSharpClicker.db");

        return dbFilePath;
    }
}
