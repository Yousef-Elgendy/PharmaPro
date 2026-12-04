using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class StockInItemConfiguration : IEntityTypeConfiguration<StockInItem>
{
    public void Configure(EntityTypeBuilder<StockInItem> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.CostPrice).HasColumnType("decimal(18,2)");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_StockInItem_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_StockInItem_CostPrice", "[CostPrice] > 0");
        });

        builder.HasOne(i => i.StockIn)
               .WithMany(t => t.Items)
               .HasForeignKey(i => i.StockInId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany(p => p.StockInItems)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Batch)
               .WithMany(b => b.StockInItems)
               .HasForeignKey(i => i.BatchId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
