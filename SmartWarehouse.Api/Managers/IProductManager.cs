using SmartWarehouse.Api.Dtos;

namespace SmartWarehouse.Api.Managers;

public interface IProductManager
{
    Task<ApiResult<PagedResult<ProductDto>>> GetPagedAsync(string companyId, int page, int pageSize, string? search, string? category);
    Task<ApiResult<IReadOnlyList<ProductDto>>> GetByCompanyAsync(string companyId);
    Task<ApiResult<ProductDto>> GetByIdAsync(int id, string companyId);
    Task<ApiResult<ProductDto>> CreateAsync(CreateProductDto dto);
    Task<ApiResult<ProductDto>> UpdateAsync(UpdateProductDto dto);
    Task<ApiResult<bool>> DeleteAsync(DeleteDto dto);
}
