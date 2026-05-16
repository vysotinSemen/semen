using System;
using System.Collections.Generic;

namespace Warehouse.Core.Interfaces;

public interface IInvoiceService
{
    IReadOnlyList<Models.Invoice> GetAll();
    IReadOnlyList<Models.Invoice> GetByWarehouseId(int warehouseId);
    Models.Invoice? GetById(int id);
    void Add(Models.Invoice invoice);
    void Update(Models.Invoice invoice);
    void Delete(int id);
}