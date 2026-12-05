using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class StockInTransactionConfiguration : IEntityTypeConfiguration<StockInTransaction>
{
    public void Configure(EntityTypeBuilder<StockInTransaction> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.ReferenceNumber).HasMaxLength(100);
        builder.Property(t => t.Notes).HasMaxLength(500);
        builder.Property(t => t.TransactionDate).HasDefaultValueSql("GETUTCDATE()");

        builder.HasOne(t => t.Supplier)
               .WithMany(s => s.StockInTransactions)
               .HasForeignKey(t => t.SupplierId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.RecordedBy)
               .WithMany(u => u.StockInTransactions)
               .HasForeignKey(t => t.RecordedByUserId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
