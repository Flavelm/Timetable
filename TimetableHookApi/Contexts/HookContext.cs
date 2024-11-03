using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models;

namespace TimetableHookApi.Contexts;

public sealed class HookContext : DbContext
{
    public HookContext(DbContextOptions<HookContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    public DbSet<PendingHookModel> PendingHooks { get; set; } = null!;
    public DbSet<HookModel> Hook { get; init; } = null!;
}