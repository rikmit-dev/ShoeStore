namespace ShoeStore.Models;

public partial class Size
{
    public int SizeId { get; set; }

    public decimal Value { get; set; }

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();
}
