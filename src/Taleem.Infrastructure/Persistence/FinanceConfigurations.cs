using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Title).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Amount).HasPrecision(18, 2);
    }
}

public class TeacherAdvanceConfiguration : IEntityTypeConfiguration<TeacherAdvance>
{
    public void Configure(EntityTypeBuilder<TeacherAdvance> builder)
    {
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Amount).HasPrecision(18, 2);
        builder.HasOne(a => a.Teacher)
               .WithMany()
               .HasForeignKey(a => a.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class NewsConfiguration : IEntityTypeConfiguration<News>
{
    public void Configure(EntityTypeBuilder<News> builder)
    {
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Title).IsRequired().HasMaxLength(500);
        builder.Property(n => n.Content).IsRequired();
    }
}
