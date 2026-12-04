using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Shopping.Model;

public class PurchaseOrder
{
    //naming follow convention so that it was auto-recognised as key
    public int PurchaseOrderId { get; set; }
    public DateTime TimeStamp { get; set; }

    public List<StockItem> Items { get; } = new();
}

