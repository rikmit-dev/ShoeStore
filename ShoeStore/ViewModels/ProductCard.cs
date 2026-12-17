using System.Globalization;

namespace ShoeStore.ViewModels
{
    public class ProductCard
    {
        private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("ru-RU");

        public int ProductId { get; set; }
        public string Description { get; set; } = string.Empty;
        public Uri ImageUri { get; set; } = null!;
        public string Category { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Manufacturer { get; set; } = string.Empty;
        public string Composition { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public decimal Price { get; set; }
        public int TotalQuantity { get; set; }

        public bool HasDiscount => Price < BasePrice;
        public bool IsLowStock => TotalQuantity <= 3;
        public bool IsManyStock => TotalQuantity > 5;

        public string HeaderText => $"{Manufacturer} | {Name}";
        public string QuantityText => TotalQuantity > 5 ? "много" : "мало";
        public string PriceText => Price.ToString("N2", Culture) + " ₽";
        public string BasePriceText => BasePrice.ToString("N2", Culture) + " ₽";
    }
}
