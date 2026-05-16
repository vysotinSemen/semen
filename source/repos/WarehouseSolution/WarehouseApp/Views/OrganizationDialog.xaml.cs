using System.Windows;
using System.Windows.Input;

namespace WarehouseApp.Views;

public partial class OrganizationDialog : Window
{
    public string OrganizationName { get; private set; } = string.Empty;

    public OrganizationDialog(string? name = null)
    {
        InitializeComponent();
        if (name != null)
        {
            NameTextBox.Text = name;
            Title = "Изменить организацию";
        }

        ContentRendered += OnContentRendered;
    }

    private void OnContentRendered(object? sender, System.EventArgs e)
    {
        NameTextBox.Focus();
        Keyboard.Focus(NameTextBox);
        if (!string.IsNullOrEmpty(NameTextBox.Text))
            NameTextBox.SelectAll();
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameTextBox.Text))
        {
            MessageBox.Show("Введите наименование организации", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            NameTextBox.Focus();
            return;
        }
        OrganizationName = NameTextBox.Text.Trim();
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e) => Close();
}
