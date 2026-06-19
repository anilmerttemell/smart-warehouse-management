namespace SmartWarehouse.Api.Entities;

public static class UnitCodes
{
    public const string Piece = "Adet";
    public const string Kilogram = "Kg";
    public const string Liter = "Lt";
    public const string Box = "Koli";
    public const string Package = "Paket";
    public const string Meter = "Metre";

    public static readonly string[] All = [Piece, Kilogram, Liter, Box, Package, Meter];
    public static readonly string[] IntegerOnly = [Piece, Box, Package];
}
