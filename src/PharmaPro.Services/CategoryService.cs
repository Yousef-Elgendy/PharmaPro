using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Category;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync(CategoryQueryDto query)
    {
        var q = _db.Categories.AsNoTracking().AsQueryable();

        if (!query.IncludeInactive)
            q = q.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(c => c.Name.ToLower().Contains(term)
                          || (c.Description != null && c.Description.ToLower().Contains(term)));
        }

        return await q
            .OrderBy(c => c.Name)
            .Select(c => new CategoryResponseDto
            {
                Id           = c.Id,
                Name         = c.Name,
                Description  = c.Description,
                IsActive     = c.IsActive,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .ToListAsync();
    }

    public async Task<CategoryResponseDto?> GetByIdAsync(int id)
    {
        return await _db.Categories
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CategoryResponseDto
            {
                Id           = c.Id,
                Name         = c.Name,
                Description  = c.Description,
                IsActive     = c.IsActive,
                ProductCount = c.Products.Count(p => p.IsActive)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<CategoryResponseDto> CreateAsync(CreateCategoryDto dto)
    {
        var name = dto.Name.Trim();
        var exists = await _db.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower());
        if (exists)
            throw new InvalidOperationException($"Category '{name}' already exists.");

        var category = new Category
        {
            Name        = name,
            Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
            IsActive    = true
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return new CategoryResponseDto
        {
            Id           = category.Id,
            Name         = category.Name,
            Description  = category.Description,
            IsActive     = category.IsActive,
            ProductCount = 0
        };
    }

    public async Task<CategoryResponseDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return null;

        var name = dto.Name.Trim();
        var duplicate = await _db.Categories
            .AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != id);
        if (duplicate)
            throw new InvalidOperationException($"Category '{name}' already exists.");

        category.Name        = name;
        category.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();

        await _db.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return false;

        category.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null) return false;

        var hasProducts = await _db.Products.AnyAsync(p => p.CategoryId == id);
        if (hasProducts)
            throw new InvalidOperationException(
                "Cannot delete category because it is linked to existing products. Deactivate it instead.");

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();
        return true;
    }
}
