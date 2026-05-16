using System.Windows;
using System.Windows.Input;

namespace WarehouseApp.Views;

public partial class WarehouseDialog : Window
{
    public string WarehouseName { get; private set; } = string.Empty;

    public WarehouseDialog(string? name = null)
    {
        InitializeComponent();
        if (name != null)
        {
            NameTextBox.Text = name;
            Title = "Изменить склад";
        }
        ContentRendered += (_, _) =>
        {
            NameTextBox.Focus();
            Keyboard.Focus(NameTextBox);
        };
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Введите наименование склада", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            NameTextBox.Focus();
            return;
        }
        WarehouseName = NameTextBox.Text.Trim();
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
}
