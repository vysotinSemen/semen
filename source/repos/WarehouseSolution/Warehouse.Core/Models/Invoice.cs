namespace Warehouse.Core.Models;

public enum InvoiceType
{
    Incoming,
    Outgoing
}

public class Invoice
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public InvoiceType Type { get; set; }
    public int WarehouseId { get; set; }
    public DateTime Date { get; set; }
    public bool IsConfirmed { get; set; }
}
