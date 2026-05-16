using Warehouse.Core.Models;
using WarehouseEntity = Warehouse.Core.Models.Warehouse;

namespace Warehouse.Core.Storage;

public class DataRepository
{
    private readonly bool _persist;

    public List<Organization> Organizations { get; } = new();
    public List<WarehouseEntity> Warehouses { get; } = new();
    public List<Category> Categories { get; } = new();
    public List<Manufacturer> Manufacturers { get; } = new();
    public List<Supplier> Suppliers { get; } = new();
    public List<Product> Products { get; } = new();
    public List<Invoice> Invoices { get; } = new();

    public DataRepository(bool persist = true)
    {
        _persist = persist;
    }

    public void Load()
    {
        if (_persist && JsonDataStore.TryLoad(this))
            return;

        SeedTestData();
        Save();
    }

    public void Save()
    {
        if (_persist)
            JsonDataStore.Save(this);
    }

    public void SeedTestData()
    {
        Organizations.Clear();
        Warehouses.Clear();
        Categories.Clear();
        Manufacturers.Clear();
        Suppliers.Clear();
        Products.Clear();
        Invoices.Clear();

        Organizations.AddRange(new[]
        {
            new Organization { Id = 1, Name = "Мвидео, ООО", Address = "г. Москва, ул. Пресненская наб., 2", Phone = "+7 (495) 777-77-77" },
            new Organization { Id = 2, Name = "Строй двор, ООО", Address = "г. Москва, ш. Энтузиастов, 12", Phone = "+7 (495) 555-55-55" }
        });

        Warehouses.AddRange(new[]
        {
            new WarehouseEntity { Id = 1, Name = "Склад №1", Address = "Москва, Алтуфьевское ш., 79", OrganizationId = 1 },
            new WarehouseEntity { Id = 2, Name = "Склад №2", Address = "Москва, Варшавское ш., 132", OrganizationId = 1 },
            new WarehouseEntity { Id = 3, Name = "Склад №1", Address = "Москва, Дмитровское ш., 63", OrganizationId = 2 },
            new WarehouseEntity { Id = 4, Name = "Склад №2", Address = "Москва, Каширское ш., 23", OrganizationId = 2 }
        });

        Categories.AddRange(new[]
        {
            new Category { Id = 1, Name = "Компьютеры" },
            new Category { Id = 2, Name = "Периферия" },
            new Category { Id = 3, Name = "Комплектующие" },
            new Category { Id = 4, Name = "Стройматериалы" },
            new Category { Id = 5, Name = "Отделочные материалы" }
        });

        Manufacturers.AddRange(new[]
        {
            new Manufacturer { Id = 1, Name = "Apple" },
            new Manufacturer { Id = 2, Name = "ASUS" },
            new Manufacturer { Id = 3, Name = "Samsung" },
            new Manufacturer { Id = 9, Name = "LG" },
            new Manufacturer { Id = 10, Name = "HP" },
            new Manufacturer { Id = 4, Name = "Logitech" },
            new Manufacturer { Id = 5, Name = "Sony" },
            new Manufacturer { Id = 6, Name = "Wienerberger" },
            new Manufacturer { Id = 7, Name = "Knauf" },
            new Manufacturer { Id = 8, Name = "Rockwool" }
        });

        Suppliers.AddRange(new[]
        {
            new Supplier { Id = 1, Name = "Мвидео Дистрибуция" },
            new Supplier { Id = 2, Name = "Эльдорадо Опт" },
            new Supplier { Id = 3, Name = "СтройСнаб" },
            new Supplier { Id = 4, Name = "Петрович Опт" }
        });

        Products.AddRange(new[]
        {
            new Product { Id = 1, Name = "Ноутбук Apple MacBook Air 13\" M2", CategoryId = 1, Category = "Компьютеры", ManufacturerId = 1, Manufacturer = "Apple", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 89990m, Stock = 38, WarehouseId = 1 },
            new Product { Id = 2, Name = "Ноутбук ASUS TUF Gaming A15", CategoryId = 1, Category = "Компьютеры", ManufacturerId = 2, Manufacturer = "ASUS", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 74990m, Stock = 52, WarehouseId = 1 },
            new Product { Id = 3, Name = "Монитор Samsung Odyssey G5 27\"", CategoryId = 1, Category = "Компьютеры", ManufacturerId = 3, Manufacturer = "Samsung", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 24990m, Stock = 67, WarehouseId = 1 },
            new Product { Id = 4, Name = "Монитор LG UltraGear 24\"", CategoryId = 1, Category = "Компьютеры", ManufacturerId = 9, Manufacturer = "LG", SupplierId = 2, Supplier = "Эльдорадо Опт", Price = 18990m, Stock = 84, WarehouseId = 1 },
            new Product { Id = 5, Name = "Системный блок HP Pavilion TG01", CategoryId = 1, Category = "Компьютеры", ManufacturerId = 10, Manufacturer = "HP", SupplierId = 2, Supplier = "Эльдорадо Опт", Price = 59990m, Stock = 29, WarehouseId = 1 },
            new Product { Id = 6, Name = "Мышь Logitech G502 X", CategoryId = 2, Category = "Периферия", ManufacturerId = 4, Manufacturer = "Logitech", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 5990m, Stock = 156, WarehouseId = 2 },
            new Product { Id = 7, Name = "Клавиатура Logitech MX Keys", CategoryId = 2, Category = "Периферия", ManufacturerId = 4, Manufacturer = "Logitech", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 8990m, Stock = 98, WarehouseId = 2 },
            new Product { Id = 8, Name = "Наушники Sony WH-1000XM5", CategoryId = 2, Category = "Периферия", ManufacturerId = 5, Manufacturer = "Sony", SupplierId = 2, Supplier = "Эльдорадо Опт", Price = 29990m, Stock = 73, WarehouseId = 2 },
            new Product { Id = 9, Name = "SSD Samsung 990 PRO 1 ТБ", CategoryId = 3, Category = "Комплектующие", ManufacturerId = 3, Manufacturer = "Samsung", SupplierId = 1, Supplier = "Мвидео Дистрибуция", Price = 12990m, Stock = 112, WarehouseId = 2 },
            new Product { Id = 10, Name = "Веб-камера Logitech C920", CategoryId = 2, Category = "Периферия", ManufacturerId = 4, Manufacturer = "Logitech", SupplierId = 2, Supplier = "Эльдорадо Опт", Price = 6990m, Stock = 145, WarehouseId = 2 },
            new Product { Id = 11, Name = "Кирпич облицовочный красный М150", CategoryId = 4, Category = "Стройматериалы", ManufacturerId = 6, Manufacturer = "Wienerberger", SupplierId = 3, Supplier = "СтройСнаб", Price = 24.50m, Stock = 48000, WarehouseId = 3 },
            new Product { Id = 12, Name = "Цемент М500, мешок 50 кг", CategoryId = 4, Category = "Стройматериалы", ManufacturerId = 7, Manufacturer = "Knauf", SupplierId = 3, Supplier = "СтройСнаб", Price = 389m, Stock = 1250, WarehouseId = 3 },
            new Product { Id = 13, Name = "Песок речной, м³", CategoryId = 4, Category = "Стройматериалы", ManufacturerId = 6, Manufacturer = "Wienerberger", SupplierId = 4, Supplier = "Петрович Опт", Price = 890m, Stock = 320, WarehouseId = 3 },
            new Product { Id = 14, Name = "Арматура А500С 12 мм, пог. м", CategoryId = 4, Category = "Стройматериалы", ManufacturerId = 6, Manufacturer = "Wienerberger", SupplierId = 3, Supplier = "СтройСнаб", Price = 68m, Stock = 8600, WarehouseId = 3 },
            new Product { Id = 15, Name = "Плитка тротуарная «Брусчатка» 200×100", CategoryId = 4, Category = "Стройматериалы", ManufacturerId = 6, Manufacturer = "Wienerberger", SupplierId = 4, Supplier = "Петрович Опт", Price = 450m, Stock = 5400, WarehouseId = 3 },
            new Product { Id = 16, Name = "Утеплитель Rockwool Лайт Баттс", CategoryId = 5, Category = "Отделочные материалы", ManufacturerId = 8, Manufacturer = "Rockwool", SupplierId = 4, Supplier = "Петрович Опт", Price = 890m, Stock = 780, WarehouseId = 4 },
            new Product { Id = 17, Name = "Гипсокартон Knauf 12,5 мм", CategoryId = 5, Category = "Отделочные материалы", ManufacturerId = 7, Manufacturer = "Knauf", SupplierId = 3, Supplier = "СтройСнаб", Price = 420m, Stock = 920, WarehouseId = 4 },
            new Product { Id = 18, Name = "Краска Dulux белая, 10 л", CategoryId = 5, Category = "Отделочные материалы", ManufacturerId = 7, Manufacturer = "Knauf", SupplierId = 4, Supplier = "Петрович Опт", Price = 4690m, Stock = 186, WarehouseId = 4 },
            new Product { Id = 19, Name = "Шпаклёвка Ветонит KR, 25 кг", CategoryId = 5, Category = "Отделочные материалы", ManufacturerId = 7, Manufacturer = "Knauf", SupplierId = 3, Supplier = "СтройСнаб", Price = 690m, Stock = 640, WarehouseId = 4 },
            new Product { Id = 20, Name = "Саморезы кровельные 4,8×35, 1000 шт", CategoryId = 5, Category = "Отделочные материалы", ManufacturerId = 8, Manufacturer = "Rockwool", SupplierId = 3, Supplier = "СтройСнаб", Price = 320m, Stock = 2100, WarehouseId = 4 }
        });

        var now = DateTime.Now;
        Invoices.AddRange(new[]
        {
            new Invoice { Id = 1, Number = "ПН-001", Type = InvoiceType.Incoming, WarehouseId = 1, Date = now.AddDays(-7), IsConfirmed = true },
            new Invoice { Id = 2, Number = "ПН-002", Type = InvoiceType.Incoming, WarehouseId = 3, Date = now.AddDays(-4), IsConfirmed = true },
            new Invoice { Id = 3, Number = "РН-001", Type = InvoiceType.Outgoing, WarehouseId = 2, Date = now.AddDays(-2), IsConfirmed = true }
        });
    }
}
