using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models.ChangeTracker;

namespace TimetableHookApi.Contexts;

public class LastReceiveContext(DbContextOptions<LastReceiveContext> options) : DbContext(options)
{
    //Last Received States
    public DbSet<LastReceiveStateModel> LastReceiveState { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LastReceiveStateModel>(opt =>
        {
            opt.HasKey(k => k.FilterCacheKey);
            opt.Property(k => k.FilterCacheKey).ValueGeneratedNever();
            opt.Property(b => b.LastReceive).HasColumnType("jsonb");
        });
            
    }
}