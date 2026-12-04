using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PharmaPro.Core.Entities;

namespace PharmaPro.Infrastructure.Data.Configurations;

public class SaleItemBatchConfiguration : IEntityTypeConfiguration<SaleItemBatch>
{
    public void Configure(EntityTypeBuilder<SaleItemBatch> builder)
    {
        builder.HasKey(x => x.Id);

        builder.ToTable(t =>
            t.HasCheckConstraint("CK_SaleItemBatch_QuantityTaken", "[QuantityTaken] > 0"));

        builder.HasOne(x => x.SaleItem)
               .WithMany(i => i.BatchAllocations)
               .HasForeignKey(x => x.SaleItemId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Batch)
               .WithMany(b => b.SaleItemBatches)
               .HasForeignKey(x => x.BatchId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
