using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using Warehouse.Core.Storage;

namespace Warehouse.Core.Services;

public class OrganizationService : IOrganizationService
{
    private readonly DataRepository _data;

    public OrganizationService(DataRepository data)
    {
        _data = data;
    }

    public IReadOnlyList<Organization> GetAll() => _data.Organizations.AsReadOnly();

    public Organization? GetById(int id) => _data.Organizations.FirstOrDefault(o => o.Id == id);

    public void Add(Organization org)
    {
        org.Id = _data.Organizations.Count == 0 ? 1 : _data.Organizations.Max(o => o.Id) + 1;
        _data.Organizations.Add(org);
        _data.Save();
    }

    public void Update(Organization org)
    {
        var index = _data.Organizations.FindIndex(o => o.Id == org.Id);
        if (index >= 0)
            _data.Organizations[index] = org;
        _data.Save();
    }

    public void Delete(int id)
    {
        var org = _data.Organizations.FirstOrDefault(o => o.Id == id);
        if (org == null) return;

        var warehouseIds = _data.Warehouses.Where(w => w.OrganizationId == id).Select(w => w.Id).ToHashSet();
        _data.Products.RemoveAll(p => warehouseIds.Contains(p.WarehouseId));
        _data.Invoices.RemoveAll(i => warehouseIds.Contains(i.WarehouseId));
        _data.Warehouses.RemoveAll(w => w.OrganizationId == id);
        _data.Organizations.Remove(org);
        _data.Save();
    }
}
