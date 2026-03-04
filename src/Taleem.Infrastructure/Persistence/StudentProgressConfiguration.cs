using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class StudentProgressConfiguration : IEntityTypeConfiguration<StudentProgress>
{
    public void Configure(EntityTypeBuilder<StudentProgress> builder)
    {
        builder.HasOne(sp => sp.Student)
               .WithMany()
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(sp => sp.Group)
               .WithMany()
               .OnDelete(DeleteBehavior.Restrict);
    }
}
