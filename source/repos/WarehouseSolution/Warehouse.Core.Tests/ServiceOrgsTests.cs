using global::Warehouse.Core.Models;
using global::Warehouse.Core.Services;
using global::Warehouse.Core.Storage;
using Xunit;

namespace Warehouse.Core.Tests;

public class ServiceOrgsTests
{
    private readonly DataRepository _data = new(persist: false);
    private readonly OrganizationService _service;

    public ServiceOrgsTests()
    {
        _data.SeedTestData();
        _service = new OrganizationService(_data);
    }

    [Fact]
    public void ServiceOrgsTest()
    {
        var orgs = _service.GetAll();
        Assert.Equal(2, orgs.Count);
        Assert.Contains(orgs, o => o.Name == "Мвидео, ООО");
        Assert.Contains(orgs, o => o.Name == "Строй двор, ООО");
    }

    [Fact]
    public void AddOrgTest()
    {
        var org = new Organization { Name = "Новая организация" };
        _service.Add(org);
        Assert.True(org.Id > 0);
        Assert.Equal(3, _service.GetAll().Count);
    }

    [Fact]
    public void EditOrgTest()
    {
        var org = _service.GetById(1)!;
        org.Name = "Новое имя";
        _service.Update(org);
        Assert.Equal("Новое имя", _service.GetById(1)!.Name);
    }

    [Fact]
    public void DelOrgTest()
    {
        _service.Delete(1);
        Assert.Single(_service.GetAll());
    }

    [Fact]
    public void GetByIdTest()
    {
        var found = _service.GetById(2);
        Assert.NotNull(found);
        Assert.Equal("Строй двор, ООО", found.Name);
    }
}
