
namespace Shopping.Model;

public class StockItem
{
    public int StockItemId { get; set; }
    public string Name { get; set; }
    public int Count { get; set; }

    public int PurchaseOrderId { get; set; }
    public PurchaseOrder PurchaseOrder { get; set; }
}