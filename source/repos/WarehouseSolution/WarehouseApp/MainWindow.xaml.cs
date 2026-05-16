using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Warehouse.Core.Models;
using Warehouse.Core.Services;
using Warehouse.Core.Storage;
using WarehouseEntity = global::Warehouse.Core.Models.Warehouse;
using WarehouseApp.Helpers;
using WarehouseApp.Views;

namespace WarehouseApp;

public partial class MainWindow : Window
{
    private readonly DataRepository _data = new();
    private readonly OrganizationService _orgService;
    private readonly WarehouseService _warehouseService;
    private readonly ProductService _productService;
    private readonly InvoiceService _invoiceService;

    private Organization? _currentOrganization;
    private WarehouseEntity? _currentWarehouse;

    public MainWindow()
    {
        InitializeComponent();
        _data.Load();
        _orgService = new OrganizationService(_data);
        _warehouseService = new WarehouseService(_data);
        _productService = new ProductService(_data);
        _invoiceService = new InvoiceService(_data, _productService);
        SetupDataGrid();
        Closing += (_, _) => _data.Save();
        Loaded += (_, _) => ChangeOrganization_Click(this, new RoutedEventArgs());
    }

    private void SetupDataGrid()
    {
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Наименование", Binding = new Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Категория", Binding = new Binding("Category"), Width = new DataGridLength(0.7, DataGridLengthUnitType.Star) });
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Производитель", Binding = new Binding("Manufacturer"), Width = new DataGridLength(0.8, DataGridLengthUnitType.Star) });
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Поставщик", Binding = new Binding("Supplier"), Width = new DataGridLength(0.8, DataGridLengthUnitType.Star) });
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new Binding("Price") { StringFormat = "N2" }, Width = 80 });
        ProductGrid.Columns.Add(new DataGridTextColumn { Header = "Остаток", Binding = new Binding("Stock"), Width = 70 });
    }

    private void ChangeOrganization_Click(object sender, RoutedEventArgs e)
    {
        var window = new OrganizationWindow(_orgService);
        if (IsLoaded) window.Owner = this;
        if (window.ShowDialog() == true && window.SelectedOrganization != null)
        {
            _currentOrganization = _orgService.GetById(window.SelectedOrganization.Id)
                ?? window.SelectedOrganization;
            _currentWarehouse = null;
            RefreshWarehouses();
            RefreshProducts();
            StatusOrg.Text = $"Организация: {_currentOrganization.Name}";
            StatusWh.Text = "Склад: не выбран";
        }
    }

    private void AddOrganization_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OrganizationDialog();
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            var org = new Organization { Name = dialog.OrganizationName };
            _orgService.Add(org);
            _currentOrganization = org;
            _currentWarehouse = null;
            RefreshWarehouses();
            RefreshProducts();
            StatusOrg.Text = $"Организация: {org.Name}";
            StatusWh.Text = "Склад: не выбран";
        }
    }

    private void EditOrganization_Click(object sender, RoutedEventArgs e)
    {
        if (_currentOrganization == null)
        {
            MessageBox.Show("Сначала выберите организацию", "Изменение");
            return;
        }
        var dialog = new OrganizationDialog(_currentOrganization.Name);
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            _currentOrganization.Name = dialog.OrganizationName;
            _orgService.Update(_currentOrganization);
            StatusOrg.Text = $"Организация: {_currentOrganization.Name}";
            RefreshWarehouses();
        }
    }

    private void DeleteOrganization_Click(object sender, RoutedEventArgs e)
    {
        if (_currentOrganization == null)
        {
            MessageBox.Show("Сначала выберите организацию", "Удаление");
            return;
        }
        if (!ConfirmHelper.ConfirmDelete(_currentOrganization.Name)) return;
        _orgService.Delete(_currentOrganization.Id);
        _currentOrganization = null;
        _currentWarehouse = null;
        RefreshWarehouses();
        RefreshProducts();
        StatusOrg.Text = "Организация: не выбрана";
        StatusWh.Text = "Склад: не выбран";
    }

    private void RefreshWarehouses()
    {
        WarehouseList.ItemsSource = null;
        if (_currentOrganization != null)
            WarehouseList.ItemsSource = _warehouseService.GetByOrganizationId(_currentOrganization.Id).ToList();
    }

    private void RefreshSupplierFilter()
    {
        var selected = (SupplierFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        SupplierFilter.Items.Clear();
        SupplierFilter.Items.Add(new ComboBoxItem { Content = "Все поставщики", IsSelected = true });
        if (_currentWarehouse == null) return;

        foreach (var supplier in _productService.GetByWarehouseId(_currentWarehouse.Id)
                     .Select(p => p.Supplier)
                     .Where(s => !string.IsNullOrWhiteSpace(s))
                     .Distinct()
                     .OrderBy(s => s))
            SupplierFilter.Items.Add(new ComboBoxItem { Content = supplier });

        if (!string.IsNullOrEmpty(selected))
        {
            var item = SupplierFilter.Items.Cast<ComboBoxItem>()
                .FirstOrDefault(i => i.Content?.ToString() == selected);
            if (item != null) SupplierFilter.SelectedItem = item;
        }
    }

    private void RefreshProducts()
    {
        if (_currentWarehouse == null)
        {
            ProductGrid.ItemsSource = null;
            SupplierFilter.Items.Clear();
            SupplierFilter.Items.Add(new ComboBoxItem { Content = "Все поставщики", IsSelected = true });
            StatusCount.Text = "Товаров: 0";
            return;
        }

        RefreshSupplierFilter();
        ApplyProductFilters();
    }

    private void ApplyProductFilters()
    {
        if (_currentWarehouse == null) return;

        var query = _productService.GetByWarehouseId(_currentWarehouse.Id).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchBox.Text))
        {
            var term = SearchBox.Text.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(term) ||
                                     p.Category.ToLower().Contains(term) ||
                                     p.Manufacturer.ToLower().Contains(term) ||
                                     p.Supplier.ToLower().Contains(term));
        }

        var supplier = (SupplierFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        if (!string.IsNullOrEmpty(supplier) && supplier != "Все поставщики")
            query = query.Where(p => p.Supplier == supplier);

        var sort = (SortFilter.SelectedItem as ComboBoxItem)?.Content?.ToString();
        query = sort switch
        {
            "По наименованию" => query.OrderBy(p => p.Name),
            "По цене" => query.OrderBy(p => p.Price),
            "По остатку" => query.OrderBy(p => p.Stock),
            "По поставщику" => query.OrderBy(p => p.Supplier),
            _ => query
        };

        var list = query.ToList();
        ProductGrid.ItemsSource = list;
        StatusCount.Text = $"Товаров: {list.Count}";
    }

    private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyProductFilters();

    private void WarehouseList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (WarehouseList.SelectedItem is WarehouseEntity wh)
        {
            _currentWarehouse = wh;
            RefreshProducts();
            StatusWh.Text = $"Склад: {wh.Name}";
        }
    }

    private void NewWarehouse_Click(object sender, RoutedEventArgs e)
    {
        if (_currentOrganization == null) { MessageBox.Show("Сначала выберите организацию"); return; }
        var dialog = new WarehouseDialog();
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            var wh = new WarehouseEntity { Name = dialog.WarehouseName, OrganizationId = _currentOrganization.Id };
            _warehouseService.Add(wh);
            RefreshWarehouses();
        }
    }

    private void EditWarehouse_Click(object sender, RoutedEventArgs e)
    {
        if (WarehouseList.SelectedItem is not WarehouseEntity wh) { MessageBox.Show("Выберите склад"); return; }
        var dialog = new WarehouseDialog(wh.Name);
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            wh.Name = dialog.WarehouseName;
            _warehouseService.Update(wh);
            RefreshWarehouses();
            if (_currentWarehouse?.Id == wh.Id)
                StatusWh.Text = $"Склад: {wh.Name}";
        }
    }

    private void DeleteWarehouse_Click(object sender, RoutedEventArgs e)
    {
        if (WarehouseList.SelectedItem is not WarehouseEntity wh) { MessageBox.Show("Выберите склад"); return; }
        if (!ConfirmHelper.ConfirmDelete(wh.Name)) return;
        _warehouseService.Delete(wh.Id);
        if (_currentWarehouse?.Id == wh.Id)
        {
            _currentWarehouse = null;
            RefreshProducts();
            StatusWh.Text = "Склад: не выбран";
        }
        RefreshWarehouses();
    }

    private void AddProduct_Click(object sender, RoutedEventArgs e)
    {
        if (_currentWarehouse == null) { MessageBox.Show("Сначала выберите склад"); return; }
        var dialog = new ProductDialog();
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Product != null)
        {
            dialog.Product.WarehouseId = _currentWarehouse.Id;
            _productService.Add(dialog.Product);
            RefreshProducts();
        }
    }

    private void EditProduct_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is not Product product) { MessageBox.Show("Выберите товар"); return; }
        var dialog = new ProductDialog(product);
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Product != null)
        {
            _productService.Update(dialog.Product);
            RefreshProducts();
        }
    }

    private void DeleteProduct_Click(object sender, RoutedEventArgs e)
    {
        if (ProductGrid.SelectedItem is not Product product) { MessageBox.Show("Выберите товар"); return; }
        if (!ConfirmHelper.ConfirmDelete(product.Name)) return;
        _productService.Delete(product.Id);
        RefreshProducts();
    }

    private void ProductGrid_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        EditProduct_Click(sender, e);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyProductFilters();

    private void ClearSearch_Click(object sender, RoutedEventArgs e)
    {
        SearchBox.Text = "";
        ApplyProductFilters();
    }

    private void AllInvoices_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceWindow(_invoiceService, _productService, _warehouseService, _orgService)
        {
            Owner = this
        };
        window.Show();
    }

    private void CreateInvoice_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InvoiceEditDialog(_warehouseService, _orgService);
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true && dialog.Invoice != null)
        {
            _invoiceService.Add(dialog.Invoice);
            MessageBox.Show("Накладная создана", "Накладные");
        }
    }

    private void EditInvoice_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceWindow(_invoiceService, _productService, _warehouseService, _orgService)
        {
            Owner = this
        };
        window.Show();
    }

    private void DeleteInvoice_Click(object sender, RoutedEventArgs e)
    {
        var window = new InvoiceWindow(_invoiceService, _productService, _warehouseService, _orgService)
        {
            Owner = this
        };
        window.Show();
    }

    private void OpenOrganizations_Click(object sender, RoutedEventArgs e)
    {
        ChangeOrganization_Click(sender, e);
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();
}
