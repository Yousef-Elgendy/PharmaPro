using PharmaPro.Core.DTOs.Sale;

namespace PharmaPro.Core.Interfaces;

public interface ISaleService
{
    Task<(IEnumerable<SaleResponseDto> Items, int TotalCount)> GetAllAsync(SaleQueryDto query);
    Task<SaleResponseDto?> GetByIdAsync(int id);
    Task<SaleResponseDto> CreateAsync(CreateSaleDto dto, int cashierUserId);
    Task<SaleResponseDto?> VoidAsync(int saleId, VoidSaleDto dto, int adminUserId);
}
