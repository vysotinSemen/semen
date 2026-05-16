using System.Windows;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using Warehouse.App.ViewModels;
using WarehouseApp.Helpers;

namespace WarehouseApp.Views;

public partial class OrganizationWindow : Window
{
    private readonly OrganizationViewModel _viewModel;

    public Organization? SelectedOrganization { get; private set; }

    public OrganizationWindow(IOrganizationService orgService)
    {
        InitializeComponent();
        _viewModel = new OrganizationViewModel(orgService);
        OrganizationList.ItemsSource = _viewModel.Organizations;
        OrganizationList.SelectionChanged += (_, _) =>
        {
            StatusText.Text = OrganizationList.SelectedItem is Organization org
                ? $"Выбрана организация: {org.Name}"
                : "Выберите организацию";
        };
    }

    private void OrganizationList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (OrganizationList.SelectedItem is Organization org)
        {
            SelectedOrganization = org;
            DialogResult = true;
            Close();
        }
    }

    private void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrganizationList.SelectedItem is Organization org)
        {
            SelectedOrganization = org;
            DialogResult = true;
        }
        Close();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private void NewOrganization_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OrganizationDialog();
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
            _viewModel.AddOrganization(dialog.OrganizationName);
    }

    private void EditOrganization_Click(object sender, RoutedEventArgs e)
    {
        if (OrganizationList.SelectedItem is not Organization org)
        {
            MessageBox.Show("Выберите организацию в списке", "Изменение",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var dialog = new OrganizationDialog(org.Name);
        if (IsLoaded) dialog.Owner = this;
        if (dialog.ShowDialog() == true)
            _viewModel.UpdateOrganization(org, dialog.OrganizationName);
    }

    private void DeleteOrganization_Click(object sender, RoutedEventArgs e)
    {
        if (OrganizationList.SelectedItem is not Organization org)
        {
            MessageBox.Show("Выберите организацию в списке", "Удаление",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (ConfirmHelper.ConfirmDelete(org.Name))
            _viewModel.DeleteOrganization(org);
    }
}
