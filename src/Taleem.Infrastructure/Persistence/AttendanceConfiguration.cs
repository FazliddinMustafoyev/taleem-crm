using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
{
    public void Configure(EntityTypeBuilder<Attendance> builder)
    {
        builder.HasOne(a => a.Student)
               .WithMany()
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Group)
               .WithMany()
               .OnDelete(DeleteBehavior.Restrict);
    }
}
