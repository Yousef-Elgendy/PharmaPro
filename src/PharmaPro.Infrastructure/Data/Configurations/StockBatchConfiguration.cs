using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class StockBatchConfiguration : IEntityTypeConfiguration<StockBatch>
{
    public void Configure(EntityTypeBuilder<StockBatch> builder)
    {
        builder.HasKey(b => b.Id);
        builder.Property(b => b.BatchNumber).IsRequired().HasMaxLength(100);
        builder.Property(b => b.CostPrice).HasColumnType("decimal(18,2)");

        // DB-level check constraints
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_StockBatch_QuantityReceived", "[QuantityReceived] > 0");
            t.HasCheckConstraint("CK_StockBatch_QuantityRemaining", "[QuantityRemaining] >= 0");
            t.HasCheckConstraint("CK_StockBatch_CostPrice", "[CostPrice] > 0");
        });

        // Ignore computed properties — not mapped to columns
        builder.Ignore(b => b.IsExpired);
        builder.Ignore(b => b.IsExhausted);
        builder.Ignore(b => b.IsAvailableForSale);

        builder.HasOne(b => b.Product)
               .WithMany(p => p.StockBatches)
               .HasForeignKey(b => b.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Supplier)
               .WithMany(s => s.StockBatches)
               .HasForeignKey(b => b.SupplierId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.StockIn)
               .WithMany()
               .HasForeignKey(b => b.StockInId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
