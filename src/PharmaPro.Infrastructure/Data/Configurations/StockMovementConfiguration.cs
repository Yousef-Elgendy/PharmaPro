using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.MovementType).IsRequired().HasConversion<string>();
        builder.Property(m => m.Reference).HasMaxLength(200);
        builder.Property(m => m.MovedAt).HasDefaultValueSql("GETUTCDATE()");

        builder.ToTable(t =>
            t.HasCheckConstraint("CK_StockMovement_QuantityChange", "[QuantityChange] <> 0"));

        builder.HasOne(m => m.Product)
               .WithMany(p => p.StockMovements)
               .HasForeignKey(m => m.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Batch)
               .WithMany(b => b.StockMovements)
               .HasForeignKey(m => m.BatchId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.User)
               .WithMany(u => u.StockMovements)
               .HasForeignKey(m => m.UserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
