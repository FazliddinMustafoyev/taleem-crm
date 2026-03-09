using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class TaleemDbContext : DbContext
{
    public TaleemDbContext(DbContextOptions<TaleemDbContext> options)
        : base(options)
    {
    }
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Teacher> Teachers { get; set; }    
    public DbSet<Group> Groups { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<StudentProgress> StudentProgresses { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<TeacherAdvance> TeacherAdvances { get; set; }
    public DbSet<News> News { get; set; }
    public DbSet<Room> Rooms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaleemDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
