using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TimetableTelegramBot.Model;
using TimetableTelegramBot.Model.Filter;

namespace TimetableTelegramBot.Contexts;

public sealed class UserContext : DbContext
{
    public UserContext(DbContextOptions<UserContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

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
            .HasForeignKey(e => e.SettingsId)
            .IsRequired();
        modelBuilder.Entity<UserSettingsModel>().Property(e => e.EventFilter)
            .HasConversion(
                e => FilterToBinaryConverter.Convert(e),
                bytes => FilterToBinaryConverter.Convert(bytes)
            );
    }
}