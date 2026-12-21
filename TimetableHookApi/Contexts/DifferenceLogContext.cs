using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Contexts;

public class DifferenceLogContext(DbContextOptions<DifferenceLogContext> options) : DbContext(options)
{
    public DbSet<DifferenceLogEntry> DifferenceLog { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DifferenceLogEntry>(opt =>
        {
            opt.HasKey(k => k.Id);
            opt.Property(k => k.Id).ValueGeneratedOnAdd();
            opt.Property(b => b.Difference).HasColumnType("jsonb");
        });
            
    }
}