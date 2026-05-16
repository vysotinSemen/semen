namespace Warehouse.Core.Models;

public class Warehouse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public int OrganizationId { get; set; }

    public override string ToString() => Name;
}
