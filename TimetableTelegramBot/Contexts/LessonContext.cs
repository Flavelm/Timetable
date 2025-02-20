using Microsoft.EntityFrameworkCore;
using TimetableTelegramBot.Model.Timetable;

namespace TimetableTelegramBot.Contexts;

public class LessonContext(DbContextOptions<LessonContext> options) : DbContext(options)
{
    public DbSet<LessonModel> Lessons { get; set; } = null!;
    /*public DbSet<MoodleModel> Moodle { get; set; } = null!;*/

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        /*modelBuilder.Entity<MoodleModel>(entity =>
        {
            entity.HasKey(e => e.Id);
        });*/
        modelBuilder.Entity<LessonModel>(entity =>
        {
            entity.Ignore(e => e.Time);
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedNever();
            /*entity.HasMany(e => e.Moodle) //Need write insert in BackendCache in uncommented 
                .WithMany(e => e.Lesson)
                .UsingEntity(j => j.ToTable("LessonToMoodleJoinTable"));*/
            entity.Property(e => e.Moodle).HasConversion(
                m => MoodleModel.ToString(m),
                s => MoodleModel.FromArray(s).ToArray());
        });
    }
}