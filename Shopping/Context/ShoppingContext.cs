using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using Shopping.Model;

namespace Shopping.Context;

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
        var folder = Environment.SpecialFolder.LocalApplicationData;
        var path = Environment.GetFolderPath(folder);
        DbPath = System.IO.Path.Join(path, "shopping.db");
    }

    // The following configures EF to create a Sqlite database file in the
    // special "local" folder for your platform.
    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite($"Data Source={DbPath}");
}