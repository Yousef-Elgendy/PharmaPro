using PharmaPro.Core.DTOs.Category;

namespace PharmaPro.Core.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryResponseDto>> GetAllAsync(CategoryQueryDto query);
    Task<CategoryResponseDto?> GetByIdAsync(int id);
    Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto);
    Task<CategoryResponseDto?> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<bool> DeactivateAsync(int id);
    Task<bool> DeleteAsync(int id);
}
