using Microsoft.EntityFrameworkCore;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Contexts;

public class LessonContext(DbContextOptions<LessonContext> options) : DbContext(options)
{
    public DbSet<LessonModel> Lessons { get; set; } = null!;
    public DbSet<MoodleModel> Moodles { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MoodleModel>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
        modelBuilder.Entity<LessonModel>(entity =>
        {
            entity.Ignore(e => e.Time);
            entity.HasKey(e => e.Id);
            entity.HasMany(e => e.Moodle)
                  .WithOne(e => e.Lesson)
                  .HasForeignKey(e => e.LessonId);
        });
    }
}