using PharmaPro.Core.DTOs.Batch;

namespace PharmaPro.Core.Interfaces;

public interface IBatchService
{
    Task<(IEnumerable<BatchResponseDto> Items, int TotalCount)> GetBatchesAsync(BatchQueryDto query);
    Task<BatchResponseDto?> GetByIdAsync(int id);
    Task<BatchResponseDto?> AdjustAsync(int batchId, AdjustBatchDto dto, int userId);
    Task<(IEnumerable<StockMovementResponseDto> Items, int TotalCount)> GetMovementsAsync(StockMovementQueryDto query);
}
