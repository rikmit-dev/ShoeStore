namespace ShoeStore.Services
{
    public class CartItem
    {
        public int StockItemId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Available { get; set; }
        public decimal Total => Price * Quantity;
    }
}
