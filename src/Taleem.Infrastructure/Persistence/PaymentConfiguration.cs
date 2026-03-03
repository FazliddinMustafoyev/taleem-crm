using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Taleem.Domain.Entities;

namespace Taleem.Infrastructure.Persistence;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount)
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.LeftAmount)
               .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Bonus)
               .HasColumnType("decimal(18,2)");
    }
}
