namespace ShoeStore.ViewModels
{
    public class SizeOption
    {
        public int StockItemId { get; init; }
        public decimal Size { get; init; }
        public int Free { get; init; }
        public int Stock { get; init; }
        public string Text => $"{Size:0.#} (доступно: {Free})";
    }
}
