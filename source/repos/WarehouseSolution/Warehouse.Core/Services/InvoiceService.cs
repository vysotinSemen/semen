using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using Warehouse.Core.Storage;

namespace Warehouse.Core.Services;

public class InvoiceService : IInvoiceService
{
    private readonly DataRepository _data;
    private readonly IProductService _productService;

    public InvoiceService(DataRepository data, IProductService productService)
    {
        _data = data;
        _productService = productService;
    }

    public IReadOnlyList<Invoice> GetAll() => _data.Invoices.AsReadOnly();

    public IReadOnlyList<Invoice> GetByWarehouseId(int warehouseId)
        => _data.Invoices.Where(i => i.WarehouseId == warehouseId).ToList().AsReadOnly();

    public Invoice? GetById(int id) => _data.Invoices.FirstOrDefault(i => i.Id == id);

    public void Add(Invoice invoice)
    {
        invoice.Id = _data.Invoices.Count == 0 ? 1 : _data.Invoices.Max(i => i.Id) + 1;
        _data.Invoices.Add(invoice);
        _data.Save();
    }

    public void Update(Invoice invoice)
    {
        var index = _data.Invoices.FindIndex(i => i.Id == invoice.Id);
        if (index >= 0)
            _data.Invoices[index] = invoice;
        _data.Save();
    }

    public void Delete(int id)
    {
        var invoice = _data.Invoices.FirstOrDefault(i => i.Id == id);
        if (invoice != null)
        {
            _data.Invoices.Remove(invoice);
            _data.Save();
        }
    }

    public void ConfirmInvoice(int invoiceId, int productId, int quantity)
    {
        var invoice = _data.Invoices.FirstOrDefault(i => i.Id == invoiceId);
        if (invoice == null || invoice.IsConfirmed) return;

        var product = _productService.GetById(productId);
        if (product == null || product.WarehouseId != invoice.WarehouseId) return;

        product.Stock = invoice.Type == InvoiceType.Incoming
            ? product.Stock + quantity
            : product.Stock - quantity;

        if (product.Stock < 0) product.Stock = 0;
        _productService.Update(product);

        invoice.IsConfirmed = true;
        Update(invoice);
    }
}
