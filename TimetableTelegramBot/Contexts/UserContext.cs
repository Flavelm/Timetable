using Microsoft.EntityFrameworkCore;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Contexts;

public sealed class UserContext(DbContextOptions<UserContext> options) : DbContext(options)
{
    public DbSet<ProfileModel> Profile { get; set; } = null!;
    public DbSet<UserSettingsModel> UserSettings { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProfileModel>()
            .UseTpcMappingStrategy();
        modelBuilder.Entity<TelegramProfileModel>()
            .UseTpcMappingStrategy();
        modelBuilder.Entity<UserSettingsModel>()
            .HasMany(e => e.Profiles)
            .WithOne(e => e.Settings)
            .HasForeignKey(e => e.SettingsId);
        modelBuilder.Entity<UserSettingsModel>().Property(e => e.EventFilter)
            .HasConversion(
                e => FilterToBinaryConverter.Convert(e),
                bytes => FilterToBinaryConverter.Convert(bytes)
            );
    }
}