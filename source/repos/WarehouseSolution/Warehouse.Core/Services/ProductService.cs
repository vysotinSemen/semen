using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using Warehouse.Core.Storage;

namespace Warehouse.Core.Services;

public class ProductService : IProductService
{
    private readonly DataRepository _data;

    public ProductService(DataRepository data)
    {
        _data = data;
    }

    public IReadOnlyList<Product> GetAll() => _data.Products.AsReadOnly();

    public IReadOnlyList<Product> GetByWarehouseId(int warehouseId)
        => _data.Products.Where(p => p.WarehouseId == warehouseId).ToList().AsReadOnly();

    public Product? GetById(int id) => _data.Products.FirstOrDefault(p => p.Id == id);

    public void Add(Product product)
    {
        product.Id = _data.Products.Count == 0 ? 1 : _data.Products.Max(p => p.Id) + 1;
        _data.Products.Add(product);
        _data.Save();
    }

    public void Update(Product product)
    {
        var index = _data.Products.FindIndex(p => p.Id == product.Id);
        if (index >= 0)
            _data.Products[index] = product;
        _data.Save();
    }

    public void Delete(int id)
    {
        var product = _data.Products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            _data.Products.Remove(product);
            _data.Save();
        }
    }
}
