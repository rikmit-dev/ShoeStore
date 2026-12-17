namespace ShoeStore.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public int SubcategoryId { get; set; }

    public int ManufacturerId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Composition { get; set; } = null!;

    public decimal Price { get; set; }

    public string? ImageFile { get; set; }

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<StockItem> StockItems { get; set; } = new List<StockItem>();

    public virtual Subcategory Subcategory { get; set; } = null!;
}
