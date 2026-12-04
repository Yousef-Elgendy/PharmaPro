using PharmaPro.Core.DTOs.StockIn;

namespace PharmaPro.Core.Interfaces;

public interface IStockInService
{
    Task<(IEnumerable<StockInResponseDto> Items, int TotalCount)> GetAllAsync(StockInQueryDto query);
    Task<StockInResponseDto?> GetByIdAsync(int id);
    Task<StockInResponseDto> CreateAsync(CreateStockInDto dto, int userId);
}
