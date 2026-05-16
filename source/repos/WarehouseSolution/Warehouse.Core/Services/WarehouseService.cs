using Warehouse.Core.Interfaces;
using Warehouse.Core.Storage;
using WarehouseEntity = Warehouse.Core.Models.Warehouse;

namespace Warehouse.Core.Services;

public class WarehouseService : IWarehouseService
{
    private readonly DataRepository _data;

    public WarehouseService(DataRepository data)
    {
        _data = data;
    }

    public IReadOnlyList<WarehouseEntity> GetAll() => _data.Warehouses.AsReadOnly();

    public IReadOnlyList<WarehouseEntity> GetByOrganizationId(int organizationId)
        => _data.Warehouses.Where(w => w.OrganizationId == organizationId).ToList().AsReadOnly();

    public WarehouseEntity? GetById(int id) => _data.Warehouses.FirstOrDefault(w => w.Id == id);

    public void Add(WarehouseEntity warehouse)
    {
        warehouse.Id = _data.Warehouses.Count == 0 ? 1 : _data.Warehouses.Max(w => w.Id) + 1;
        _data.Warehouses.Add(warehouse);
        _data.Save();
    }

    public void Update(WarehouseEntity warehouse)
    {
        var index = _data.Warehouses.FindIndex(w => w.Id == warehouse.Id);
        if (index >= 0)
            _data.Warehouses[index] = warehouse;
        _data.Save();
    }

    public void Delete(int id)
    {
        var warehouse = _data.Warehouses.FirstOrDefault(w => w.Id == id);
        if (warehouse == null) return;

        _data.Products.RemoveAll(p => p.WarehouseId == id);
        _data.Invoices.RemoveAll(i => i.WarehouseId == id);
        _data.Warehouses.Remove(warehouse);
        _data.Save();
    }
}
