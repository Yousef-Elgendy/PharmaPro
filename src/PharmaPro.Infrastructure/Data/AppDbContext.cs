using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.Entities;
using PharmaPro.Infrastructure.Data.Configurations;
using System.Reflection;

namespace PharmaPro.Infrastructure.Data;

/// <summary>
/// Central EF Core DbContext for the Pharmacy Management System.
///
/// Design notes:
/// - All entity configurations live in separate IEntityTypeConfiguration classes
///   (found automatically via ApplyConfigurationsFromAssembly).
/// - No ASP.NET Identity is used — we manage users and password hashing ourselves
///   to keep the schema clean and simple for a coursework project.
/// - All timestamps use UTC (DateTime.UtcNow / GETUTCDATE()) to avoid timezone bugs.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<StockInTransaction> StockInTransactions => Set<StockInTransaction>();
    public DbSet<StockInItem> StockInItems => Set<StockInItem>();
    public DbSet<StockBatch> StockBatches => Set<StockBatch>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();
    public DbSet<SaleItemBatch> SaleItemBatches => Set<SaleItemBatch>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Auto-discovers all IEntityTypeConfiguration<T> in this assembly
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}
