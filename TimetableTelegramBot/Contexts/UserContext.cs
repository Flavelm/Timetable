using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Contexts;

public class UserContext(DbContextOptions<UserContext> options) : DbContext(options)
{
    public DbSet<UserSettingsModel> UserSettings { get; set; } = null!;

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