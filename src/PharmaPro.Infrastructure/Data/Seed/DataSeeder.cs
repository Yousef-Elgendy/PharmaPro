using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Enums;

namespace PharmaPro.Infrastructure.Data.Seed;

/// <summary>
/// Seeds the database with default roles, users, categories, products, suppliers, and stock batches.
/// Called at application startup only when the relevant tables are empty (idempotent).
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        // Run any pending migrations automatically on SQL Server, or ensure created on SQLite/InMemory
        if (db.Database.IsSqlServer())
        {
            await db.Database.MigrateAsync();
        }
        else
        {
            await db.Database.EnsureCreatedAsync();
        }

        await SeedUsersAsync(db);
        await SeedCategoriesAsync(db);
        await SeedSuppliersAsync(db);
        await SeedProductsAsync(db);
        await SeedStockAsync(db);
    }

    // ─── Users ────────────────────────────────────────────────────────────────

    private static async Task SeedUsersAsync(AppDbContext db)
    {
        if (await db.Users.AnyAsync()) return;

        var users = new List<User>
        {
            new()
            {
                FullName = "System Administrator",
                Email = "admin@pharmacy.local",
                // BCrypt hash of "Admin@123" — generated at seed time
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                FullName = "Sara Hassan",
                Email = "sara@pharmacy.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Clerk@123"),
                Role = UserRole.SalesClerk,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            },
            new()
            {
                FullName = "Omar Nasser",
                Email = "omar@pharmacy.local",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Stock@123"),
                Role = UserRole.StockManager,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            }
        };

        await db.Users.AddRangeAsync(users);
        await db.SaveChangesAsync();
    }

    // ─── Categories ───────────────────────────────────────────────────────────

    private static async Task SeedCategoriesAsync(AppDbContext db)
    {
        if (await db.Categories.AnyAsync()) return;

        var categories = new List<Category>
        {
            new() { Name = "Antibiotics",    Description = "Medicines that kill or inhibit bacteria" },
            new() { Name = "Painkillers",    Description = "Analgesics for pain relief" },
            new() { Name = "Vitamins",       Description = "Nutritional supplements and vitamins" },
            new() { Name = "Antidiabetics",  Description = "Medicines for diabetes management" },
            new() { Name = "Antihypertensives", Description = "Medicines for high blood pressure" },
            new() { Name = "Antacids",       Description = "Medicines for acid reflux and stomach issues" },
        };

        await db.Categories.AddRangeAsync(categories);
        await db.SaveChangesAsync();
    }

    // ─── Suppliers ────────────────────────────────────────────────────────────

    private static async Task SeedSuppliersAsync(AppDbContext db)
    {
        if (await db.Suppliers.AnyAsync()) return;

        var suppliers = new List<Supplier>
        {
            new()
            {
                Name = "EgyPharma Co.",
                ContactPerson = "Ahmed Khalil",
                Phone = "+201001234567",
                Email = "orders@egypharma.com",
                Address = "10 Tahrir Square, Cairo, Egypt",
                IsActive = true
            },
            new()
            {
                Name = "MedLine Distribution",
                ContactPerson = "Layla Samir",
                Phone = "+201119876543",
                Email = "supply@medline.eg",
                Address = "55 El-Haram Street, Giza, Egypt",
                IsActive = true
            },
        };

        await db.Suppliers.AddRangeAsync(suppliers);
        await db.SaveChangesAsync();
    }

    // ─── Products ─────────────────────────────────────────────────────────────

    private static async Task SeedProductsAsync(AppDbContext db)
    {
        if (await db.Products.AnyAsync()) return;

        var antibiotics    = await db.Categories.FirstAsync(c => c.Name == "Antibiotics");
        var painkillers    = await db.Categories.FirstAsync(c => c.Name == "Painkillers");
        var vitamins       = await db.Categories.FirstAsync(c => c.Name == "Vitamins");
        var antidiabetics  = await db.Categories.FirstAsync(c => c.Name == "Antidiabetics");
        var antihypertensives = await db.Categories.FirstAsync(c => c.Name == "Antihypertensives");
        var antacids       = await db.Categories.FirstAsync(c => c.Name == "Antacids");

        var products = new List<Product>
        {
            new()
            {
                Name = "Amoxicillin 500mg",
                SKU = "AMX-500",
                Barcode = "6281001234501",
                Price = 45.00m,
                ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400",
                ReorderLevel = 20,
                CategoryId = antibiotics.Id
            },
            new()
            {
                Name = "Augmentin 625mg",
                SKU = "AUG-625",
                Barcode = "6281001234502",
                Price = 95.00m,
                ImageUrl = "https://images.unsplash.com/photo-1587854692152-cbe660dbde88?w=400",
                ReorderLevel = 15,
                CategoryId = antibiotics.Id
            },
            new()
            {
                Name = "Panadol Extra",
                SKU = "PAN-EXT",
                Barcode = "6281001234503",
                Price = 20.00m,
                ImageUrl = "https://images.unsplash.com/photo-1550572017-edd951b55104?w=400",
                ReorderLevel = 50,
                CategoryId = painkillers.Id
            },
            new()
            {
                Name = "Brufen 400mg",
                SKU = "BRF-400",
                Barcode = "6281001234504",
                Price = 18.50m,
                ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400",
                ReorderLevel = 30,
                CategoryId = painkillers.Id
            },
            new()
            {
                Name = "Vitamin C 1000mg",
                SKU = "VIT-C1000",
                Barcode = "6281001234505",
                Price = 55.00m,
                ImageUrl = "https://images.unsplash.com/photo-1471864190281-a93a3070b6de?w=400",
                ReorderLevel = 25,
                CategoryId = vitamins.Id
            },
            new()
            {
                Name = "Metformin 500mg",
                SKU = "MET-500",
                Barcode = "6281001234506",
                Price = 30.00m,
                ImageUrl = "https://images.unsplash.com/photo-1550572017-edd951b55104?w=400",
                ReorderLevel = 20,
                CategoryId = antidiabetics.Id
            },
            new()
            {
                Name = "Concor 5mg",
                SKU = "CON-5",
                Barcode = "6281001234507",
                Price = 65.00m,
                ImageUrl = "https://images.unsplash.com/photo-1587854692152-cbe660dbde88?w=400",
                ReorderLevel = 15,
                CategoryId = antihypertensives.Id
            },
            new()
            {
                Name = "Nexium 40mg",
                SKU = "NEX-40",
                Barcode = "6281001234508",
                Price = 110.00m,
                ImageUrl = "https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400",
                ReorderLevel = 10,
                CategoryId = antacids.Id
            },
        };

        await db.Products.AddRangeAsync(products);
        await db.SaveChangesAsync();
    }

    // ─── Stock (Batches + Transactions) ───────────────────────────────────────

    private static async Task SeedStockAsync(AppDbContext db)
    {
        if (await db.StockBatches.AnyAsync()) return;

        var stockManager = await db.Users.FirstAsync(u => u.Role == UserRole.StockManager);
        var supplier1    = await db.Suppliers.FirstAsync(s => s.Name == "EgyPharma Co.");
        var supplier2    = await db.Suppliers.FirstAsync(s => s.Name == "MedLine Distribution");

        // Create a stock-in transaction
        var transaction = new StockInTransaction
        {
            SupplierId = supplier1.Id,
            RecordedByUserId = stockManager.Id,
            ReferenceNumber = "PO-2024-001",
            Notes = "Initial stock delivery",
            TransactionDate = DateTime.UtcNow.AddDays(-30)
        };
        db.StockInTransactions.Add(transaction);
        await db.SaveChangesAsync();

        // Create batches and stock-in items for all products
        var products = await db.Products.ToListAsync();
        var now = DateTime.UtcNow;

        var batchData = new[]
        {
            // (ProductSKU, BatchNumber, Qty, Cost, ExpiryMonthsFromNow, SupplierId)
            ("AMX-500",   "AMX-B001", 100, 30.00m,  18, supplier1.Id),
            ("AMX-500",   "AMX-B002",  50, 32.00m,   6, supplier1.Id), // near expiry
            ("AUG-625",   "AUG-B001",  80, 65.00m,  24, supplier1.Id),
            ("PAN-EXT",   "PAN-B001", 200, 12.00m,  12, supplier2.Id),
            ("BRF-400",   "BRF-B001", 150, 11.00m,  15, supplier2.Id),
            ("VIT-C1000", "VIT-B001",  60, 35.00m,  36, supplier1.Id),
            ("MET-500",   "MET-B001",  90, 20.00m,  18, supplier2.Id),
            ("CON-5",     "CON-B001",  40, 45.00m,  24, supplier1.Id),
            ("NEX-40",    "NEX-B001",  30, 75.00m,  12, supplier2.Id),
            ("NEX-40",    "NEX-B002",   5, 75.00m,  -1, supplier2.Id), // already expired
        };

        foreach (var (sku, batchNum, qty, cost, expiryMonths, suppId) in batchData)
        {
            var product = products.First(p => p.SKU == sku);
            var expiryDate = now.AddMonths(expiryMonths);

            var batch = new StockBatch
            {
                BatchNumber       = batchNum,
                ProductId         = product.Id,
                SupplierId        = suppId,
                StockInId         = transaction.Id,
                QuantityReceived  = qty,
                QuantityRemaining = qty,
                CostPrice         = cost,
                ExpiryDate        = expiryDate,
                ReceivedAt        = transaction.TransactionDate
            };
            db.StockBatches.Add(batch);
            await db.SaveChangesAsync(); // Save to get batch Id

            db.StockInItems.Add(new StockInItem
            {
                StockInId  = transaction.Id,
                ProductId  = product.Id,
                BatchId    = batch.Id,
                Quantity   = qty,
                CostPrice  = cost
            });

            // Log initial stock movement
            var totalRemaining = await db.StockBatches
                .Where(b => b.ProductId == product.Id)
                .SumAsync(b => b.QuantityRemaining);

            db.StockMovements.Add(new StockMovement
            {
                ProductId      = product.Id,
                BatchId        = batch.Id,
                UserId         = stockManager.Id,
                MovementType   = MovementType.StockIn,
                QuantityChange = qty,
                QuantityAfter  = totalRemaining,
                Reference      = $"STOCKIN-{transaction.Id:D5}",
                MovedAt        = transaction.TransactionDate
            });
        }

        await db.SaveChangesAsync();
    }
}
