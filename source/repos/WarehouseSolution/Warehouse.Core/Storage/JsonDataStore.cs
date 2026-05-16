using System.IO;
using System.Text.Json;
using Warehouse.Core.Models;
using WarehouseEntity = Warehouse.Core.Models.Warehouse;

namespace Warehouse.Core.Storage;

internal static class JsonDataStore
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private static string FilePath
    {
        get
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "WarehouseApp");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "data.json");
        }
    }

    private sealed class Snapshot
    {
        public List<Organization> Organizations { get; set; } = new();
        public List<WarehouseEntity> Warehouses { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
        public List<Manufacturer> Manufacturers { get; set; } = new();
        public List<Supplier> Suppliers { get; set; } = new();
        public List<Product> Products { get; set; } = new();
        public List<Invoice> Invoices { get; set; } = new();
    }

    public static bool TryLoad(DataRepository repo)
    {
        if (!File.Exists(FilePath))
            return false;

        try
        {
            var json = File.ReadAllText(FilePath);
            var data = JsonSerializer.Deserialize<Snapshot>(json, Options);
            if (data == null)
                return false;

            repo.Organizations.Clear();
            repo.Warehouses.Clear();
            repo.Categories.Clear();
            repo.Manufacturers.Clear();
            repo.Suppliers.Clear();
            repo.Products.Clear();
            repo.Invoices.Clear();

            repo.Organizations.AddRange(data.Organizations);
            repo.Warehouses.AddRange(data.Warehouses);
            repo.Categories.AddRange(data.Categories);
            repo.Manufacturers.AddRange(data.Manufacturers);
            repo.Suppliers.AddRange(data.Suppliers);
            repo.Products.AddRange(data.Products);
            repo.Invoices.AddRange(data.Invoices);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void Save(DataRepository repo)
    {
        var data = new Snapshot
        {
            Organizations = repo.Organizations.ToList(),
            Warehouses = repo.Warehouses.ToList(),
            Categories = repo.Categories.ToList(),
            Manufacturers = repo.Manufacturers.ToList(),
            Suppliers = repo.Suppliers.ToList(),
            Products = repo.Products.ToList(),
            Invoices = repo.Invoices.ToList()
        };

        var json = JsonSerializer.Serialize(data, Options);
        File.WriteAllText(FilePath, json);
    }
}
