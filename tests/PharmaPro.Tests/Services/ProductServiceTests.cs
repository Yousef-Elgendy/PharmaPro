using PharmaPro.Core.DTOs.Product;
using PharmaPro.Core.Entities;
using PharmaPro.Services;
using PharmaPro.Tests.Helpers;

namespace PharmaPro.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task CreateAsync_DuplicateSku_CaseInsensitive_ThrowsInvalidOperationException()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, _, category, _) = await testDb.SeedBasicsAsync();
        var service = new ProductService(testDb.Context);

        await service.CreateAsync(new CreateProductDto
        {
            Name       = "Amoxicillin 500mg",
            SKU        = "AMX-500",
            Price      = 45m,
            CategoryId = category.Id
        });

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateProductDto
            {
                Name       = "Amoxicillin Copy",
                SKU        = "  amx-500 ",
                Price      = 50m,
                CategoryId = category.Id
            }));

        Assert.Contains("already exists", ex.Message);
    }

    [Fact]
    public async Task CreateAsync_DuplicateBarcode_ThrowsInvalidOperationException()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, _, category, _) = await testDb.SeedBasicsAsync();
        var service = new ProductService(testDb.Context);

        await service.CreateAsync(new CreateProductDto
        {
            Name       = "Panadol",
            SKU        = "PAN-1",
            Barcode    = "628100000001",
            Price      = 20m,
            CategoryId = category.Id
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateProductDto
            {
                Name       = "Panadol Extra",
                SKU        = "PAN-2",
                Barcode    = "628100000001",
                Price      = 25m,
                CategoryId = category.Id
            }));
    }

    [Fact]
    public async Task CreateAsync_MultipleNullBarcodes_Succeeds()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, _, category, _) = await testDb.SeedBasicsAsync();
        var service = new ProductService(testDb.Context);

        var p1 = await service.CreateAsync(new CreateProductDto
        {
            Name = "Prod A", SKU = "SKU-A", Barcode = null, Price = 10m, CategoryId = category.Id
        });
        var p2 = await service.CreateAsync(new CreateProductDto
        {
            Name = "Prod B", SKU = "SKU-B", Barcode = "   ", Price = 12m, CategoryId = category.Id
        });

        Assert.Null(p1.Barcode);
        Assert.Null(p2.Barcode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5.5)]
    public async Task CreateAsync_NonPositivePrice_ThrowsArgumentException(decimal invalidPrice)
    {
        using var testDb = new SqliteTestDb();
        var (_, _, _, category, _) = await testDb.SeedBasicsAsync();
        var service = new ProductService(testDb.Context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateProductDto
            {
                Name = "Bad Price Med", SKU = "BAD-1", Price = invalidPrice, CategoryId = category.Id
            }));
    }

    [Fact]
    public async Task CreateAsync_NegativeReorderLevel_ThrowsArgumentException()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, _, category, _) = await testDb.SeedBasicsAsync();
        var service = new ProductService(testDb.Context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync(new CreateProductDto
            {
                Name = "Bad Reorder", SKU = "BAD-2", Price = 10m, ReorderLevel = -1, CategoryId = category.Id
            }));
    }

    [Fact]
    public async Task GetLowStockAsync_ExcludesExpiredBatches_AndDetectsLowStock()
    {
        using var testDb = new SqliteTestDb();
        var (_, _, stockMgr, category, supplier) = await testDb.SeedBasicsAsync();

        var lowProduct = new Product
        {
            Name = "Nexium 40mg", SKU = "NEX-40", Price = 100m, ReorderLevel = 10, CategoryId = category.Id
        };
        var okProduct = new Product
        {
            Name = "Vitamin C", SKU = "VIT-C", Price = 30m, ReorderLevel = 10, CategoryId = category.Id
        };
        testDb.Context.Products.AddRange(lowProduct, okProduct);
        await testDb.Context.SaveChangesAsync();

        // lowProduct: 8 valid + 50 expired -> AvailableStock is 8 (<= ReorderLevel 10 => LOW STOCK)
        await testDb.AddBatchAsync(lowProduct.Id, supplier.Id, stockMgr.Id, "NEX-OK", 8, DateTime.UtcNow.AddMonths(6));
        await testDb.AddBatchAsync(lowProduct.Id, supplier.Id, stockMgr.Id, "NEX-EXP", 50, DateTime.UtcNow.AddDays(-2));

        // okProduct: 25 valid (> ReorderLevel 10 => IN STOCK)
        await testDb.AddBatchAsync(okProduct.Id, supplier.Id, stockMgr.Id, "VIT-OK", 25, DateTime.UtcNow.AddMonths(6));

        var service = new ProductService(testDb.Context);
        var lowStock = (await service.GetLowStockAsync()).ToList();

        Assert.Single(lowStock);
        Assert.Equal("NEX-40", lowStock[0].SKU);
        Assert.Equal(8, lowStock[0].AvailableStock);
        Assert.Equal("low_stock", lowStock[0].StockStatus);
    }
}
