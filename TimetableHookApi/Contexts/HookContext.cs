using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models;

namespace TimetableHookApi.Contexts;

public class HookContext(IConfiguration configuration) : DbContext
{
    public DbSet<PendingHookModel> PendingHooks { get; set; } = null!;
    public DbSet<HookModel> Hook { get; init; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(configuration.GetConnectionString("Default"));
    }
}