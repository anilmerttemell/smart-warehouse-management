namespace SmartWarehouse.Api.Entities;

public class InventoryStock : BaseEntity
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int WarehouseLocationId { get; set; }
    public WarehouseLocation WarehouseLocation { get; set; } = null!;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = UnitCodes.Piece;
}
