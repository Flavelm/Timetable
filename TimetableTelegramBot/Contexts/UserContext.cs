using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Contexts;

public class UserContext(IConfiguration configuration) : DbContext
{
    public DbSet<UserSettingsModel> UserSettings { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseInMemoryDatabase("TimetableBot");
        //optionsBuilder.UseSqlite(configuration.GetConnectionString("Default"));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserSettingsModel>()
            .Property(e => e.EventFilter)
            .HasConversion(
                e => FilterToBinaryConverter.Convert(e),
                bytes => FilterToBinaryConverter.Convert(bytes)
            );
    }
}