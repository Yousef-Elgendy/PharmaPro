using Microsoft.EntityFrameworkCore;
using PharmaPro.Core.DTOs.Supplier;
using PharmaPro.Core.Entities;
using PharmaPro.Core.Interfaces;
using PharmaPro.Infrastructure.Data;

namespace PharmaPro.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;

    public SupplierService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<(IEnumerable<SupplierResponseDto> Items, int TotalCount)> GetAllAsync(SupplierQueryDto query)
    {
        var q = _db.Suppliers.AsNoTracking().AsQueryable();

        if (!query.IncludeInactive)
            q = q.Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            q = q.Where(s => s.Name.ToLower().Contains(term)
                          || (s.Phone != null && s.Phone.ToLower().Contains(term))
                          || (s.Email != null && s.Email.ToLower().Contains(term)));
        }

        var total = await q.CountAsync();
        var page = Math.Max(1, query.Page);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        var items = await q
            .OrderBy(s => s.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new SupplierResponseDto
            {
                Id            = s.Id,
                Name          = s.Name,
                ContactPerson = s.ContactPerson,
                Phone         = s.Phone,
                Email         = s.Email,
                Address       = s.Address,
                IsActive      = s.IsActive,
                TotalStockIns = s.StockInTransactions.Count
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<SupplierResponseDto?> GetByIdAsync(int id)
    {
        return await _db.Suppliers
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new SupplierResponseDto
            {
                Id            = s.Id,
                Name          = s.Name,
                ContactPerson = s.ContactPerson,
                Phone         = s.Phone,
                Email         = s.Email,
                Address       = s.Address,
                IsActive      = s.IsActive,
                TotalStockIns = s.StockInTransactions.Count
            })
            .FirstOrDefaultAsync();
    }

    public async Task<SupplierResponseDto> CreateAsync(CreateSupplierDto dto)
    {
        var name = dto.Name.Trim();
        if (await _db.Suppliers.AnyAsync(s => s.Name.ToLower() == name.ToLower()))
            throw new InvalidOperationException($"Supplier '{name}' already exists.");

        var supplier = new Supplier
        {
            Name          = name,
            ContactPerson = TrimOrNull(dto.ContactPerson),
            Phone         = TrimOrNull(dto.Phone),
            Email         = TrimOrNull(dto.Email),
            Address       = TrimOrNull(dto.Address),
            IsActive      = true
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        return (await GetByIdAsync(supplier.Id))!;
    }

    public async Task<SupplierResponseDto?> UpdateAsync(int id, UpdateSupplierDto dto)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null) return null;

        var name = dto.Name.Trim();
        if (await _db.Suppliers.AnyAsync(s => s.Name.ToLower() == name.ToLower() && s.Id != id))
            throw new InvalidOperationException($"Supplier '{name}' already exists.");

        supplier.Name          = name;
        supplier.ContactPerson = TrimOrNull(dto.ContactPerson);
        supplier.Phone         = TrimOrNull(dto.Phone);
        supplier.Email         = TrimOrNull(dto.Email);
        supplier.Address       = TrimOrNull(dto.Address);

        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeactivateAsync(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null) return false;

        supplier.IsActive = false;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null) return false;

        var hasStockIns = await _db.StockInTransactions.AnyAsync(t => t.SupplierId == id);
        if (hasStockIns)
            throw new InvalidOperationException(
                "Cannot delete supplier because it is linked to stock-in records. Deactivate it instead.");

        _db.Suppliers.Remove(supplier);
        await _db.SaveChangesAsync();
        return true;
    }

    private static string? TrimOrNull(string? val) =>
        string.IsNullOrWhiteSpace(val) ? null : val.Trim();
}
