using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
{
    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasOne(t => t.Course)
               .WithMany(c => c.Teachers)
               .HasForeignKey(t => t.CourseId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
