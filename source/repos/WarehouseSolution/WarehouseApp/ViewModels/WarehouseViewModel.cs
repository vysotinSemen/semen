using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Warehouse.Core.Commands;
using Warehouse.Core.Interfaces;
using Warehouse.Core.Models;
using WarehouseEntity = global::Warehouse.Core.Models.Warehouse;

namespace Warehouse.App.ViewModels;

public class WarehouseViewModel : ViewModelBase
{
    private readonly IWarehouseService _service;
    private WarehouseEntity? _selectedWarehouse;

    public ObservableCollection<WarehouseEntity> Warehouses { get; } = new();

    public WarehouseEntity? SelectedWarehouse
    {
        get => _selectedWarehouse;
        set
        {
            _selectedWarehouse = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasSelection));
            DeleteCommand.RaiseCanExecuteChanged();
        }
    }

    public bool HasSelection => SelectedWarehouse != null;

    public int CurrentOrganizationId { get; set; }
    public string CurrentOrganizationName { get; }

    public RelayCommand DeleteCommand { get; }
    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }

    public event Action<WarehouseEntity>? EditRequested;
    public event Action? AddRequested;

    public WarehouseViewModel(IWarehouseService service, int organizationId, string organizationName)
    {
        _service = service;
        CurrentOrganizationId = organizationId;
        CurrentOrganizationName = organizationName;

        DeleteCommand = new RelayCommand(_ => DeleteWarehouse(), _ => HasSelection);
        AddCommand = new RelayCommand(_ => AddRequested?.Invoke());
        EditCommand = new RelayCommand(_ => { if (HasSelection) EditRequested?.Invoke(SelectedWarehouse!); }, _ => HasSelection);

        Refresh();
    }

    public void Refresh()
    {
        Warehouses.Clear();
        foreach (var wh in _service.GetByOrganizationId(CurrentOrganizationId))
            Warehouses.Add(wh);
    }

    public void AddWarehouse(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        var wh = new WarehouseEntity { Name = name, OrganizationId = CurrentOrganizationId };
        _service.Add(wh);
        Refresh();
    }

    public void UpdateWarehouse(WarehouseEntity wh, string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return;
        wh.Name = name;
        _service.Update(wh);
        Refresh();
    }

    private void DeleteWarehouse()
    {
        if (SelectedWarehouse == null) return;
        _service.Delete(SelectedWarehouse.Id);
        SelectedWarehouse = null;
        Refresh();
    }
}