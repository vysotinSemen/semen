using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;

namespace WarehouseApp.Views;

public partial class InvoiceEditDialog : Window
{
    private readonly Invoice? _editing;
    private readonly IWarehouseService _warehouseService;
    private readonly IOrganizationService _organizationService;

    public Invoice? Invoice { get; private set; }

    public InvoiceEditDialog(
        IWarehouseService warehouseService,
        IOrganizationService organizationService,
        Invoice? invoice = null)
    {
        InitializeComponent();
        _warehouseService = warehouseService;
        _organizationService = organizationService;
        _editing = invoice;

        foreach (var org in _organizationService.GetAll())
            OrgBox.Items.Add(new ComboBoxItem { Content = org.Name, Tag = org.Id });

        if (invoice != null)
        {
            Title = "Изменить накладную";
            NumberBox.Text = invoice.Number;
            TypeBox.SelectedIndex = invoice.Type == InvoiceType.Incoming ? 0 : 1;
            DateBox.SelectedDate = invoice.Date;
            ConfirmedBox.IsChecked = invoice.IsConfirmed;

            var orgItem = OrgBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i =>
                i.Tag is int id && _warehouseService.GetByOrganizationId(id).Any(w => w.Id == invoice.WarehouseId));
            if (orgItem != null)
                OrgBox.SelectedItem = orgItem;

            var whItem = WarehouseBox.Items.Cast<ComboBoxItem>().FirstOrDefault(i =>
                i.Tag is int wid && wid == invoice.WarehouseId);
            if (whItem != null)
                WarehouseBox.SelectedItem = whItem;
        }
        else
        {
            if (OrgBox.Items.Count > 0)
                OrgBox.SelectedIndex = 0;
            TypeBox.SelectedIndex = 0;
            DateBox.SelectedDate = DateTime.Now;
            RefreshWarehouses();
        }
    }

    private void OrgBox_Changed(object sender, SelectionChangedEventArgs e) => RefreshWarehouses();

    private void RefreshWarehouses()
    {
        var selectedWhId = WarehouseBox.SelectedItem is ComboBoxItem cur && cur.Tag is int id ? id : (int?)null;
        WarehouseBox.Items.Clear();
        if (OrgBox.SelectedItem is ComboBoxItem item && item.Tag is int orgId)
        {
            var orgName = item.Content?.ToString() ?? "";
            foreach (var wh in _warehouseService.GetByOrganizationId(orgId))
            {
                WarehouseBox.Items.Add(new ComboBoxItem
                {
                    Content = $"{wh.Name} ({orgName})",
                    Tag = wh.Id
                });
            }

            if (selectedWhId.HasValue)
            {
                var whItem = WarehouseBox.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Tag is int wid && wid == selectedWhId.Value);
                if (whItem != null)
                {
                    WarehouseBox.SelectedItem = whItem;
                    return;
                }
            }
            if (WarehouseBox.Items.Count > 0)
                WarehouseBox.SelectedIndex = 0;
        }
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NumberBox.Text))
        {
            MessageBox.Show("Введите номер накладной", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (WarehouseBox.SelectedItem is not ComboBoxItem whItem || whItem.Tag is not int whId)
        {
            MessageBox.Show("Выберите склад", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!DateBox.SelectedDate.HasValue)
        {
            MessageBox.Show("Выберите дату", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var type = TypeBox.SelectedItem is ComboBoxItem typeItem && typeItem.Tag?.ToString() == "Outgoing"
            ? InvoiceType.Outgoing
            : InvoiceType.Incoming;

        Invoice = new Invoice
        {
            Number = NumberBox.Text.Trim(),
            Type = type,
            WarehouseId = whId,
            Date = DateBox.SelectedDate.Value,
            IsConfirmed = ConfirmedBox.IsChecked == true
        };

        if (_editing != null)
            Invoice.Id = _editing.Id;

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
}
