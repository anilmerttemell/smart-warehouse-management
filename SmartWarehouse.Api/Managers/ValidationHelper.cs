using SmartWarehouse.Api.Entities;

namespace SmartWarehouse.Api.Managers;

public static class ValidationHelper
{
    public static bool HasCompanyId(string? companyId) => !string.IsNullOrWhiteSpace(companyId);

    public static bool IsValidUnit(string unit) => UnitCodes.All.Contains(unit);

    public static bool IsValidQuantity(decimal quantity, string unit)
    {
        if (quantity <= 0 || !IsValidUnit(unit))
        {
            return false;
        }

        return !UnitCodes.IntegerOnly.Contains(unit) || decimal.Truncate(quantity) == quantity;
    }
}
