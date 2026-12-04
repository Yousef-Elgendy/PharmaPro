using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.HasKey(i => i.Id);
        builder.Property(i => i.UnitPrice).HasColumnType("decimal(18,2)");
        builder.Property(i => i.SubTotal).HasColumnType("decimal(18,2)");

        builder.ToTable(t =>
        {
            t.HasCheckConstraint("CK_SaleItem_Quantity", "[Quantity] > 0");
            t.HasCheckConstraint("CK_SaleItem_UnitPrice", "[UnitPrice] > 0");
        });

        builder.HasOne(i => i.Sale)
               .WithMany(s => s.Items)
               .HasForeignKey(i => i.SaleId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(i => i.Product)
               .WithMany(p => p.SaleItems)
               .HasForeignKey(i => i.ProductId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
