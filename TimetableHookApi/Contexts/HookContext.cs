using Microsoft.EntityFrameworkCore;
using TimetableHookApi.Models;

namespace TimetableHookApi.Contexts;

public class HookContext : DbContext
{
    public DbSet<PendingHookModel> PendingHooks { get; set; } = null!;
    public DbSet<HookModel> Hook { get; init; } = null!;
}