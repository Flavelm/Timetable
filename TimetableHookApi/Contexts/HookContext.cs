using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models;

namespace TimetableHookApi.Contexts;

public class HookContext(DbContextOptions<HookContext> options) : DbContext(options)
{
    public DbSet<PendingHookModel> PendingHooks { get; set; } = null!;
    public DbSet<HookModel> Hook { get; init; } = null!;
}