namespace SmartWarehouse.Api.Entities;

public class WarehouseLocation : BaseEntity
{
    public string Zone { get; set; } = string.Empty;
    public string Aisle { get; set; } = string.Empty;
    public string Shelf { get; set; } = string.Empty;
    public decimal Capacity { get; set; }
    public string CapacityUnit { get; set; } = UnitCodes.Piece;
    public ICollection<InventoryStock> Stocks { get; set; } = new List<InventoryStock>();
}
