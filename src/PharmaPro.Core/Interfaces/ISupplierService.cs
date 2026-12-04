using PharmaPro.Core.DTOs.Supplier;

namespace PharmaPro.Core.Interfaces;

public interface ISupplierService
{
    Task<(IEnumerable<SupplierResponseDto> Items, int TotalCount)> GetAllAsync(SupplierQueryDto query);
    Task<SupplierResponseDto?> GetByIdAsync(int id);
    Task<SupplierResponseDto> CreateAsync(CreateSupplierDto dto);
    Task<SupplierResponseDto?> UpdateAsync(int id, UpdateSupplierDto dto);
    Task<bool> DeactivateAsync(int id);
    Task<bool> DeleteAsync(int id);
}
