using C48_API_Project_G02.Contexts;
using C48_API_Project_G02.Data_Seeding;
using Microsoft.EntityFrameworkCore;

namespace C48_API_Project_G02
{
    public  static class ProgramExtension
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();
            if(pending.Count>0)
            {
                logger.LogInformation("Applying {Count} Pending Migrations", pending.Count);
                await dbContext.Database.MigrateAsync();
            }
            var filepath = Path.Combine(app.Environment.ContentRootPath, "Data Seeding", "Files");
            await ClinicDataSeeder.SeedAsync(dbContext, filepath, logger);

        }
    }
}
