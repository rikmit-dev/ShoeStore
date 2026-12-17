namespace ShoeStore.ViewModels
{
    public class OrderItemRow
    {
        public int OrderItemId { get; init; }
        public string Product { get; init; } = string.Empty;
        public string Manufacturer { get; init; } = string.Empty;
        public decimal Size { get; init; }
        public int Quantity { get; init; }
        public decimal UnitPrice { get; init; }
        public decimal Total => Quantity * UnitPrice;
    }
}
