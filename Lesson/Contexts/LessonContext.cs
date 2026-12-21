using Lesson.Model;
using Lesson.Model.Lesson;
using Microsoft.EntityFrameworkCore;

namespace Lesson.Contexts;

public class LessonContext(DbContextOptions<LessonContext> options) : DbContext(options)
{
    public DbSet<LessonModel> Lessons { get; set; } = null!;
    public DbSet<GroupModel> Groups { get; set; } = null!;
    public DbSet<TeacherModel> Teachers { get; set; } = null!;
    public DbSet<RoomModel> Rooms { get; set; } = null!;
    public DbSet<WeekModel> Weeks { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LessonModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Moodle).HasConversion(
                m => Moodle.ToString(m),
                s => Moodle.FromArray(s).ToArray());
            entity.Ignore(e => e.Time);
        });
        modelBuilder.Entity<GroupModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
        });
        modelBuilder.Entity<TeacherModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
        });
        modelBuilder.Entity<RoomModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
        });
        modelBuilder.Entity<WeekModel>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).IsRequired();
            entity.Property(e => e.Id).ValueGeneratedNever();
        });
    }
}