using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Warehouse.Core.Commands;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;

namespace Warehouse.App.ViewModels;

public class ProductViewModel : ViewModelBase
{
    private readonly IProductService _productService;
    private readonly IWarehouseService _warehouseService;
    private Product? _selectedProduct;
    private string _searchText = string.Empty;
    private int _currentWarehouseId;
    private int _currentOrganizationId;

    public ObservableCollection<Product> Products { get; } = new();
    public ObservableCollection<Product> FilteredProducts { get; } = new();

    public Product? SelectedProduct
    {
        get => _selectedProduct;
        set
        {
            _selectedProduct = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasSelection));
            DeleteProductCommand.RaiseCanExecuteChanged();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            _searchText = value;
            OnPropertyChanged();
            ApplyFilter();
        }
    }

    public bool HasSelection => SelectedProduct != null;
    public int CurrentWarehouseId => _currentWarehouseId;
    public int CurrentOrganizationId => _currentOrganizationId;

    public RelayCommand DeleteProductCommand { get; }
    public RelayCommand AddProductCommand { get; }
    public RelayCommand EditProductCommand { get; }

    public event Action<Product>? EditProductRequested;
    public event Action? AddProductRequested;

    public ProductViewModel(IProductService productService, IWarehouseService warehouseService)
    {
        _productService = productService;
        _warehouseService = warehouseService;

        DeleteProductCommand = new RelayCommand(_ => DeleteProduct(), _ => HasSelection);
        AddProductCommand = new RelayCommand(_ => AddProductRequested?.Invoke());
        EditProductCommand = new RelayCommand(_ => { if (HasSelection) EditProductRequested?.Invoke(SelectedProduct!); }, _ => HasSelection);
    }

    public void SetContext(int warehouseId, int organizationId)
    {
        _currentWarehouseId = warehouseId;
        _currentOrganizationId = organizationId;
        Refresh();
    }

    public void Refresh()
    {
        Products.Clear();
        foreach (var p in _productService.GetByWarehouseId(_currentWarehouseId))
            Products.Add(p);
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        FilteredProducts.Clear();
        var query = Products.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(_searchText))
        {
            var lower = _searchText.ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(lower) ||
                p.Category.ToLower().Contains(lower) ||
                p.Manufacturer.ToLower().Contains(lower) ||
                p.Supplier.ToLower().Contains(lower));
        }
        foreach (var p in query) FilteredProducts.Add(p);
    }

    public void AddProduct(Product product)
    {
        product.WarehouseId = _currentWarehouseId;
        _productService.Add(product);
        Refresh();
    }

    public void UpdateProduct(Product product)
    {
        _productService.Update(product);
        Refresh();
    }

    private void DeleteProduct()
    {
        if (SelectedProduct == null) return;
        _productService.Delete(SelectedProduct.Id);
        SelectedProduct = null;
        Refresh();
    }
}