using System.Collections.Generic;
using Warehouse.Core.Models;

namespace Warehouse.Core.Interfaces;

public interface IWarehouseService
{
    IReadOnlyList<Models.Warehouse> GetAll();
    IReadOnlyList<Models.Warehouse> GetByOrganizationId(int organizationId);
    Models.Warehouse? GetById(int id);
    void Add(Models.Warehouse warehouse);
    void Update(Models.Warehouse warehouse);
    void Delete(int id);
}