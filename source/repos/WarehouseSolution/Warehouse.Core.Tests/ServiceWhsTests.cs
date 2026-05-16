using global::Warehouse.Core.Services;
using global::Warehouse.Core.Storage;
using Xunit;
using WarehouseEntity = global::Warehouse.Core.Models.Warehouse;

namespace Warehouse.Core.Tests;

public class ServiceWhsTests
{
    private readonly DataRepository _data = new(persist: false);
    private readonly WarehouseService _service;

    public ServiceWhsTests()
    {
        _data.SeedTestData();
        _service = new WarehouseService(_data);
    }

    [Fact]
    public void ServiceWhsTest()
    {
        Assert.Equal(4, _service.GetAll().Count);
    }

    [Fact]
    public void AddTest()
    {
        var wh = new WarehouseEntity { Name = "Склад №4", OrganizationId = 1 };
        _service.Add(wh);
        Assert.True(wh.Id > 0);
        Assert.Equal(5, _service.GetAll().Count);
    }

    [Fact]
    public void UpdateTest()
    {
        var wh = _service.GetById(1)!;
        wh.Name = "Новое";
        _service.Update(wh);
        Assert.Equal("Новое", _service.GetById(1)!.Name);
    }

    [Fact]
    public void DeleteTest()
    {
        _service.Delete(4);
        Assert.Equal(3, _service.GetAll().Count);
    }
}
