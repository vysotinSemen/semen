using System.Windows;
using Warehouse.Core.Models;

namespace WarehouseApp.Views;

public partial class ProductDialog : Window
{
    private readonly Product? _editingProduct;

    public Product? Product { get; private set; }

    public ProductDialog(Product? product = null)
    {
        InitializeComponent();
        _editingProduct = product;
        if (product != null)
        {
            Title = "Изменить товар";
            NameBox.Text = product.Name;
            CategoryBox.Text = product.Category;
            ManufacturerBox.Text = product.Manufacturer;
            SupplierBox.Text = product.Supplier;
            PriceBox.Text = product.Price.ToString();
            StockBox.Text = product.Stock.ToString();
        }
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameBox.Text))
        {
            MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!decimal.TryParse(PriceBox.Text, out var price) || price < 0)
        {
            MessageBox.Show("Цена должна быть положительным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!int.TryParse(StockBox.Text, out var stock) || stock < 0)
        {
            MessageBox.Show("Остаток должен быть неотрицательным числом", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Product = new Product
        {
            Name = NameBox.Text.Trim(),
            Category = CategoryBox.Text.Trim(),
            Manufacturer = ManufacturerBox.Text.Trim(),
            Supplier = SupplierBox.Text.Trim(),
            Price = price,
            Stock = stock
        };

        if (_editingProduct != null)
        {
            Product.Id = _editingProduct.Id;
            Product.WarehouseId = _editingProduct.WarehouseId;
        }

        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
}
