using System.Collections.Generic;
using Warehouse.Core.Models;

namespace Warehouse.Core.Interfaces;

public interface IProductService
{
    IReadOnlyList<Product> GetAll();
    IReadOnlyList<Product> GetByWarehouseId(int warehouseId);
    Product? GetById(int id);
    void Add(Product product);
    void Update(Product product);
    void Delete(int id);
}