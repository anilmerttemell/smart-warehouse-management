using SmartWarehouse.Api.Dtos;

namespace SmartWarehouse.Api.Managers;

public interface ILocationManager
{
    Task<ApiResult<IReadOnlyList<LocationDto>>> GetByCompanyAsync(string companyId);
    Task<ApiResult<LocationDto>> CreateAsync(CreateLocationDto dto);
    Task<ApiResult<LocationDto>> UpdateAsync(UpdateLocationDto dto);
    Task<ApiResult<bool>> DeleteAsync(DeleteDto dto);
}
