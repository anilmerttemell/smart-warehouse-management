using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Entities;
using SmartWarehouse.Api.Repositories;

namespace SmartWarehouse.Api.Managers;

public class ProductManager(IProductRepository repository) : IProductManager
{
    public async Task<ApiResult<PagedResult<ProductDto>>> GetPagedAsync(string companyId, int page, int pageSize, string? search, string? category)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<PagedResult<ProductDto>>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var query = repository.Query().Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(x => x.ProductName.Contains(search) || x.ProductCode.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(x => x.Category == category);
        }

        var totalCount = await query.CountAsync();
        var products = await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToDto(x))
            .ToListAsync();

        return ApiResult<PagedResult<ProductDto>>.Ok(new PagedResult<ProductDto>
        {
            Data = products,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
        });
    }

    public async Task<ApiResult<IReadOnlyList<ProductDto>>> GetByCompanyAsync(string companyId)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<IReadOnlyList<ProductDto>>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var products = await repository.Query()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.ProductName)
            .Select(x => ToDto(x))
            .ToListAsync();

        return ApiResult<IReadOnlyList<ProductDto>>.Ok(products);
    }

    public async Task<ApiResult<ProductDto>> GetByIdAsync(int id, string companyId)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<ProductDto>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var product = await repository.GetByIdAsync(id);
        if (product is null)
        {
            return ApiResult<ProductDto>.Fail("Ürün bulunamadı.", "NotFound");
        }

        if (product.CompanyId != companyId)
        {
            return ApiResult<ProductDto>.Fail("Bu ürüne erişim yetkiniz yok.", "Forbidden");
        }

        return ApiResult<ProductDto>.Ok(ToDto(product));
    }

    public async Task<ApiResult<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var validation = Validate(dto.CompanyId, dto.ProductCode, dto.ProductName, dto.Unit, dto.MinimumStock);
        if (validation is not null)
        {
            return ApiResult<ProductDto>.Fail(validation);
        }

        var product = new Product
        {
            CompanyId = dto.CompanyId.Trim(),
            ProductCode = dto.ProductCode.Trim(),
            ProductName = dto.ProductName.Trim(),
            Category = dto.Category.Trim(),
            Unit = dto.Unit,
            MinimumStock = dto.MinimumStock
        };

        await repository.AddAsync(product);
        await repository.SaveChangesAsync();
        return ApiResult<ProductDto>.Ok(ToDto(product), "Ürün oluşturuldu.");
    }

    public async Task<ApiResult<ProductDto>> UpdateAsync(UpdateProductDto dto)
    {
        var validation = Validate(dto.CompanyId, dto.ProductCode, dto.ProductName, dto.Unit, dto.MinimumStock);
        if (validation is not null)
        {
            return ApiResult<ProductDto>.Fail(validation);
        }

        var product = await repository.GetByIdAsync(dto.Id);
        if (product is null)
        {
            return ApiResult<ProductDto>.Fail("Ürün bulunamadı.", "NotFound");
        }

        if (product.CompanyId != dto.CompanyId)
        {
            return ApiResult<ProductDto>.Fail("CompanyId uyuşmuyor.", "Forbidden");
        }

        product.ProductCode = dto.ProductCode.Trim();
        product.ProductName = dto.ProductName.Trim();
        product.Category = dto.Category.Trim();
        product.Unit = dto.Unit;
        product.MinimumStock = dto.MinimumStock;
        product.UpdatedAt = DateTime.UtcNow;
        repository.MarkModified(product);
        await repository.SaveChangesAsync();
        return ApiResult<ProductDto>.Ok(ToDto(product), "Ürün güncellendi.");
    }

    public async Task<ApiResult<bool>> DeleteAsync(DeleteDto dto)
    {
        if (!ValidationHelper.HasCompanyId(dto.CompanyId))
        {
            return ApiResult<bool>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var product = await repository.GetByIdAsync(dto.Id);
        if (product is null)
        {
            return ApiResult<bool>.Fail("Ürün bulunamadı.", "NotFound");
        }

        if (product.CompanyId != dto.CompanyId)
        {
            return ApiResult<bool>.Fail("CompanyId uyuşmuyor.", "Forbidden");
        }

        product.IsDeleted = true;
        product.UpdatedAt = DateTime.UtcNow;
        repository.MarkModified(product);
        await repository.SaveChangesAsync();
        return ApiResult<bool>.Ok(true, "Ürün silindi.");
    }

    private static string? Validate(string companyId, string productCode, string productName, string unit, decimal minimumStock)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return "CompanyId zorunludur.";
        }

        if (string.IsNullOrWhiteSpace(productCode) || string.IsNullOrWhiteSpace(productName))
        {
            return "Ürün kodu ve adı zorunludur.";
        }

        if (!ValidationHelper.IsValidUnit(unit))
        {
            return "Geçersiz birim seçildi.";
        }

        if (minimumStock < 0 || (UnitCodes.IntegerOnly.Contains(unit) && decimal.Truncate(minimumStock) != minimumStock))
        {
            return "Minimum stok seçilen birime uygun sayısal değer olmalıdır.";
        }

        return null;
    }

    private static ProductDto ToDto(Product product) => new(
        product.Id,
        product.CompanyId,
        product.ProductCode,
        product.ProductName,
        product.Category,
        product.Unit,
        product.MinimumStock,
        product.CreatedAt);
}
