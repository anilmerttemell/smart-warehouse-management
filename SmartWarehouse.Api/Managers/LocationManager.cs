using Microsoft.EntityFrameworkCore;
using SmartWarehouse.Api.Dtos;
using SmartWarehouse.Api.Repositories;

namespace SmartWarehouse.Api.Managers;

public class LocationManager(ILocationRepository repository) : ILocationManager
{
    public async Task<ApiResult<IReadOnlyList<LocationDto>>> GetByCompanyAsync(string companyId)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return ApiResult<IReadOnlyList<LocationDto>>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var locations = await repository.Query()
            .Where(x => x.CompanyId == companyId)
            .OrderBy(x => x.Zone)
            .ThenBy(x => x.Aisle)
            .ThenBy(x => x.Shelf)
            .Select(x => new LocationDto(x.Id, x.CompanyId, x.Zone, x.Aisle, x.Shelf, x.Capacity, x.CapacityUnit, x.CreatedAt))
            .ToListAsync();

        return ApiResult<IReadOnlyList<LocationDto>>.Ok(locations);
    }

    public async Task<ApiResult<LocationDto>> CreateAsync(CreateLocationDto dto)
    {
        var validation = Validate(dto.CompanyId, dto.Zone, dto.Aisle, dto.Shelf, dto.Capacity, dto.CapacityUnit);
        if (validation is not null)
        {
            return ApiResult<LocationDto>.Fail(validation);
        }

        var location = new Entities.WarehouseLocation
        {
            CompanyId = dto.CompanyId.Trim(),
            Zone = dto.Zone.Trim(),
            Aisle = dto.Aisle.Trim(),
            Shelf = dto.Shelf.Trim(),
            Capacity = dto.Capacity,
            CapacityUnit = dto.CapacityUnit
        };

        await repository.AddAsync(location);
        await repository.SaveChangesAsync();
        return ApiResult<LocationDto>.Ok(ToDto(location), "Lokasyon oluşturuldu.");
    }

    public async Task<ApiResult<LocationDto>> UpdateAsync(UpdateLocationDto dto)
    {
        var validation = Validate(dto.CompanyId, dto.Zone, dto.Aisle, dto.Shelf, dto.Capacity, dto.CapacityUnit);
        if (validation is not null)
        {
            return ApiResult<LocationDto>.Fail(validation);
        }

        var location = await repository.GetByIdAsync(dto.Id);
        if (location is null)
        {
            return ApiResult<LocationDto>.Fail("Lokasyon bulunamadı.", "NotFound");
        }

        if (location.CompanyId != dto.CompanyId)
        {
            return ApiResult<LocationDto>.Fail("CompanyId uyuşmuyor.", "Forbidden");
        }

        location.Zone = dto.Zone.Trim();
        location.Aisle = dto.Aisle.Trim();
        location.Shelf = dto.Shelf.Trim();
        location.Capacity = dto.Capacity;
        location.CapacityUnit = dto.CapacityUnit;
        location.UpdatedAt = DateTime.UtcNow;
        repository.MarkModified(location);
        await repository.SaveChangesAsync();
        return ApiResult<LocationDto>.Ok(ToDto(location), "Lokasyon güncellendi.");
    }

    public async Task<ApiResult<bool>> DeleteAsync(DeleteDto dto)
    {
        if (!ValidationHelper.HasCompanyId(dto.CompanyId))
        {
            return ApiResult<bool>.Fail("CompanyId zorunludur.", "MissingCompanyId");
        }

        var location = await repository.GetByIdAsync(dto.Id);
        if (location is null)
        {
            return ApiResult<bool>.Fail("Lokasyon bulunamadı.", "NotFound");
        }

        if (location.CompanyId != dto.CompanyId)
        {
            return ApiResult<bool>.Fail("CompanyId uyuşmuyor.", "Forbidden");
        }

        location.IsDeleted = true;
        location.UpdatedAt = DateTime.UtcNow;
        repository.MarkModified(location);
        await repository.SaveChangesAsync();
        return ApiResult<bool>.Ok(true, "Lokasyon silindi.");
    }

    private static string? Validate(string companyId, string zone, string aisle, string shelf, decimal capacity, string unit)
    {
        if (!ValidationHelper.HasCompanyId(companyId))
        {
            return "CompanyId zorunludur.";
        }

        if (string.IsNullOrWhiteSpace(zone) || string.IsNullOrWhiteSpace(aisle) || string.IsNullOrWhiteSpace(shelf))
        {
            return "Bölge, koridor ve raf zorunludur.";
        }

        if (!ValidationHelper.IsValidQuantity(capacity, unit))
        {
            return "Kapasite seçilen birime uygun sayısal değer olmalıdır.";
        }

        return null;
    }

    private static LocationDto ToDto(Entities.WarehouseLocation location) => new(
        location.Id,
        location.CompanyId,
        location.Zone,
        location.Aisle,
        location.Shelf,
        location.Capacity,
        location.CapacityUnit,
        location.CreatedAt);
}
