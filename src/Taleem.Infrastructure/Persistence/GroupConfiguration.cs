using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class GroupConfiguration : IEntityTypeConfiguration<Group>
{
    public void Configure(EntityTypeBuilder<Group> builder)
    {
        builder.HasOne(g => g.Course)
               .WithMany(c => c.Groups)
               .HasForeignKey(g => g.CourseId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(g => g.Teacher)
               .WithMany(t => t.Groups)
               .HasForeignKey(g => g.TeacherId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(g => g.Room)
               .WithMany(r => r.Groups)
               .HasForeignKey(g => g.RoomId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);
    }
}