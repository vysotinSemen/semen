using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Warehouse.Core.Commands;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;

namespace Warehouse.App.ViewModels;

public class OrganizationViewModel : ViewModelBase
{
    private readonly IOrganizationService _service;
    private Organization? _selectedOrganization;

    public ObservableCollection<Organization> Organizations { get; } = new();

    public Organization? SelectedOrganization
    {
        get => _selectedOrganization;
        set
        {
            _selectedOrganization = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasSelection));
        }
    }

    public bool HasSelection => SelectedOrganization != null;

    public RelayCommand DeleteCommand { get; }

    public OrganizationViewModel(IOrganizationService service)
    {
        _service = service;
        DeleteCommand = new RelayCommand(_ => DeleteOrganization(), _ => HasSelection);
        Refresh();
    }

    public void Refresh()
    {
        Organizations.Clear();
        foreach (var org in _service.GetAll())
            Organizations.Add(org);
    }

    public void AddOrganization(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        _service.Add(new Organization { Name = name });
        Refresh();
    }

    public void UpdateOrganization(Organization org, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        org.Name = name;
        _service.Update(org);
        Refresh();
    }

    public void DeleteOrganization(Organization org)
    {
        _service.Delete(org.Id);
        if (SelectedOrganization?.Id == org.Id)
            SelectedOrganization = null;
        Refresh();
    }

    private void DeleteOrganization()
    {
        if (SelectedOrganization != null)
            DeleteOrganization(SelectedOrganization);
    }
}

public abstract class ViewModelBase : System.ComponentModel.INotifyPropertyChanged
{
    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(name));
}
