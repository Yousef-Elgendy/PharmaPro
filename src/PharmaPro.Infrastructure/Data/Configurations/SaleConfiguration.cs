using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.SaleNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(s => s.SaleNumber).IsUnique();
        builder.Property(s => s.TotalAmount).HasColumnType("decimal(18,2)");
        builder.Property(s => s.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        builder.Property(s => s.PaymentMethod).IsRequired().HasConversion<string>();
        builder.Property(s => s.Status).IsRequired().HasConversion<string>();
        builder.Property(s => s.Notes).HasMaxLength(500);
        builder.Property(s => s.VoidReason).HasMaxLength(500);
        builder.Property(s => s.SaleDate).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(s => s.Clerk)
               .WithMany(u => u.Sales)
               .HasForeignKey(s => s.ClerkUserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.VoidedBy)
               .WithMany()
               .HasForeignKey(s => s.VoidedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
