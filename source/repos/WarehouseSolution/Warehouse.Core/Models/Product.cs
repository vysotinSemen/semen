namespace Warehouse.Core.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int WarehouseId { get; set; }

    public int CategoryId { get; set; }
    public string Category { get; set; } = "";

    public int ManufacturerId { get; set; }
    public string Manufacturer { get; set; } = "";

    public int SupplierId { get; set; }
    public string Supplier { get; set; } = "";
}
