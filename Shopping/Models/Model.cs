using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Shopping;

public class ShoppingContext : DbContext
{
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<StockItem> StockItems { get; set; }

    public string DbPath { get; }

    public ShoppingContext()
    {
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "shopping.db");
    }

    public ShoppingContext(DbContextOptions<ShoppingContext> options)
        : base(options)
    {
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}

public class PurchaseOrder
{
    //naming follow convention so that it was auto-recognised as key
    public int PurchaseOrderId { get; set; }
    public DateTime TimeStamp { get; set; }

    public List<StockItem> Items { get; } = new();
}

public class StockItem
{
    public int StockItemId { get; set; }
    public string Name { get; set; }
    public int Count { get; set; }

    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; }
}