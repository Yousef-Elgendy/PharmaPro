using PharmaPro.Core.DTOs.Product;

namespace PharmaPro.Core.Interfaces;

public interface IProductService
{
    Task<(IEnumerable<ProductResponseDto> Items, int TotalCount)> GetAllAsync(ProductQueryDto query);
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto?> GetByBarcodeAsync(string barcode);
    Task<IEnumerable<ProductResponseDto>> SearchAsync(string q);
    Task<IEnumerable<ProductResponseDto>> GetLowStockAsync();
    Task<ProductResponseDto> CreateAsync(CreateProductDto dto);
    Task<ProductResponseDto?> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeactivateAsync(int id);
}
