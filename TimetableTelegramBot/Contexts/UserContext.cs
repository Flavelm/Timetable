using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Model;

namespace TimetableTelegramBot.Contexts;

public class UserContext(IConfiguration configuration) : DbContext
{
    public DbSet<UserSettingsModel> UserSettings { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("TimetableBot");
        //optionsBuilder.UseSqlite(configuration.GetConnectionString("Default"));
    }
}