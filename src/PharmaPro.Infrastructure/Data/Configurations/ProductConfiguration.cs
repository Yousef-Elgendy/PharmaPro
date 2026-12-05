using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(200);

        // SKU: unique, required
        builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);
        builder.HasIndex(p => p.SKU).IsUnique();

        // Barcode: optional, unique when present (filtered unique index ignores NULLs)
        builder.Property(p => p.Barcode).HasMaxLength(50);
        builder.HasIndex(p => p.Barcode).IsUnique().HasFilter("[Barcode] IS NOT NULL");

        builder.Property(p => p.Price)
               .IsRequired()
               .HasColumnType("decimal(18,2)");

        // DB-level check: price must be positive
        builder.ToTable(t => t.HasCheckConstraint("CK_Product_Price", "[Price] > 0"));

        builder.Property(p => p.ImageUrl).HasMaxLength(500);
        builder.Property(p => p.ReorderLevel).HasDefaultValue(10);

        builder.HasOne(p => p.Category)
               .WithMany(c => c.Products)
               .HasForeignKey(p => p.CategoryId)
               .OnDelete(DeleteBehavior.Restrict); // Don't cascade-delete products
    }
}
