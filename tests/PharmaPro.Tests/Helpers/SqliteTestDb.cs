using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Tests.Helpers;

/// <summary>
/// Creates an isolated SQLite in-memory database per test.
/// Keeping the SqliteConnection open for the lifetime of the test ensures
/// real relational constraints, foreign keys, and BeginTransactionAsync() rollbacks work.
/// </summary>
public sealed class SqliteTestDb : IDisposable
{
    private readonly SqliteConnection _connection;
    public AppDbContext Context { get; }

    public SqliteTestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();
    }

    public static IConfiguration CreateTestConfiguration(int nearExpiryDays = 30)
    {
        var mock = new Moq.Mock<IConfiguration>();
        mock.Setup(c => c["AppSettings:NearExpiryDays"]).Returns(nearExpiryDays.ToString());
        return mock.Object;
    }

    public async Task<(User Admin, User Clerk, User StockManager, Category Category, Supplier Supplier)> SeedBasicsAsync()
    {
        var admin = new User
        {
            FullName     = "Test Admin",
            Email        = "admin@test.local",
            PasswordHash = "hash",
            Role         = UserRole.Admin,
            IsActive     = true
        };
        var clerk = new User
        {
            FullName     = "Test Clerk",
            Email        = "clerk@test.local",
            PasswordHash = "hash",
            Role         = UserRole.SalesClerk,
            IsActive     = true
        };
        var stockManager = new User
        {
            FullName     = "Test StockManager",
            Email        = "stock@test.local",
            PasswordHash = "hash",
            Role         = UserRole.StockManager,
            IsActive     = true
        };
        var category = new Category
        {
            Name        = "Antibiotics",
            Description = "Test category",
            IsActive    = true
        };
        var supplier = new Supplier
        {
            Name     = "Test Pharma Co.",
            IsActive = true
        };

        Context.Users.AddRange(admin, clerk, stockManager);
        Context.Categories.Add(category);
        Context.Suppliers.Add(supplier);
        await Context.SaveChangesAsync();

        return (admin, clerk, stockManager, category, supplier);
    }

    public async Task<StockBatch> AddBatchAsync(
        int productId, int supplierId, int recordedByUserId,
        string batchNumber, int qty, DateTime expiryDate, decimal costPrice = 10m)
    {
        var stockIn = new StockInTransaction
        {
            SupplierId       = supplierId,
            RecordedByUserId = recordedByUserId,
            TransactionDate  = DateTime.UtcNow.AddDays(-5)
        };
        Context.StockInTransactions.Add(stockIn);
        await Context.SaveChangesAsync();

        var batch = new StockBatch
        {
            BatchNumber       = batchNumber,
            ProductId         = productId,
            SupplierId        = supplierId,
            StockInId         = stockIn.Id,
            QuantityReceived  = qty,
            QuantityRemaining = qty,
            CostPrice         = costPrice,
            ExpiryDate        = expiryDate,
            ReceivedAt        = stockIn.TransactionDate
        };
        Context.StockBatches.Add(batch);
        await Context.SaveChangesAsync();
        return batch;
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
