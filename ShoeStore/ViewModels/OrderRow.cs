namespace ShoeStore.ViewModels
{
    public class OrderRow
    {
        public int OrderId { get; init; }
        public DateOnly OrderDate { get; init; }
        public string Client { get; init; } = string.Empty;
    }
}
