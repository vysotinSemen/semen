using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using WarehouseApp.Helpers;

namespace WarehouseApp.Views;

public partial class InvoiceWindow : Window
{
    private readonly IInvoiceService _invoiceService;
    private readonly IWarehouseService _warehouseService;
    private readonly IOrganizationService _organizationService;

    public InvoiceWindow(
        IInvoiceService invoiceService,
        IProductService productService,
        IWarehouseService warehouseService,
        IOrganizationService organizationService)
    {
        InitializeComponent();
        _invoiceService = invoiceService;
        _warehouseService = warehouseService;
        _organizationService = organizationService;

        OrgFilter.Items.Add(new ComboBoxItem { Content = "Все организации", Tag = -1 });
        foreach (var org in _organizationService.GetAll())
            OrgFilter.Items.Add(new ComboBoxItem { Content = org.Name, Tag = org.Id });
        OrgFilter.SelectedIndex = 0;

        Refresh();
    }

    private void Refresh()
    {
        var invoices = _invoiceService.GetAll().Select(i => new InvoiceViewModel
        {
            Id = i.Id,
            Number = i.Number,
            Type = i.Type,
            TypeName = i.Type == InvoiceType.Incoming ? "Приходная" : "Расходная",
            WarehouseId = i.WarehouseId,
            WarehouseName = _warehouseService.GetById(i.WarehouseId)?.Name ?? "?",
            Date = i.Date,
            IsConfirmed = i.IsConfirmed
        }).ToList();

        if (OrgFilter.SelectedItem is ComboBoxItem ci && ci.Tag is int oid && oid > 0)
        {
            var whIds = _warehouseService.GetByOrganizationId(oid).Select(w => w.Id).ToHashSet();
            invoices = invoices.Where(i => whIds.Contains(i.WarehouseId)).ToList();
        }

        var selectedType = (TypeFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (selectedType == "Приходная")
            invoices = invoices.Where(i => i.Type == InvoiceType.Incoming).ToList();
        else if (selectedType == "Расходная")
            invoices = invoices.Where(i => i.Type == InvoiceType.Outgoing).ToList();

        InvoiceGrid.ItemsSource = invoices;
        StatusText.Text = $"Накладных: {invoices.Count}";
    }

    private void OrgFilter_Changed(object sender, SelectionChangedEventArgs e) => Refresh();
    private void TypeFilter_Changed(object sender, SelectionChangedEventArgs e) => Refresh();

    private void NewInvoice_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InvoiceEditDialog(_warehouseService, _organizationService);
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Invoice != null)
        {
            _invoiceService.Add(dialog.Invoice);
            Refresh();
        }
    }

    private void EditInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is not InvoiceViewModel vm) return;
        OpenEdit(vm.Id);
    }

    private void InvoiceGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is InvoiceViewModel vm)
            OpenEdit(vm.Id);
    }

    private void OpenEdit(int id)
    {
        var invoice = _invoiceService.GetById(id);
        if (invoice == null) return;
        var dialog = new InvoiceEditDialog(_warehouseService, _organizationService, invoice);
        dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Invoice != null)
        {
            _invoiceService.Update(dialog.Invoice);
            Refresh();
        }
    }

    private void DeleteInvoice_Click(object sender, RoutedEventArgs e)
    {
        if (InvoiceGrid.SelectedItem is not InvoiceViewModel vm) return;
        if (!ConfirmHelper.ConfirmDelete(vm.Number)) return;
        _invoiceService.Delete(vm.Id);
        Refresh();
    }

    private class InvoiceViewModel
    {
        public int Id { get; set; }
        public string Number { get; set; } = "";
        public InvoiceType Type { get; set; }
        public string TypeName { get; set; } = "";
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = "";
        public DateTime Date { get; set; }
        public bool IsConfirmed { get; set; }
    }
}
