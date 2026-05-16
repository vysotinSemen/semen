namespace Warehouse.Core.Models;

public class Organization
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Address { get; set; } = "";
    public string Phone { get; set; } = "";

    public override string ToString() => Name;
}
