using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.ViewModels;
using System.IO;
using System.Windows;

namespace ShoeStore.Services
{
    public class CatalogService
    {
        public List<ProductCard> GetProducts(DateTime calculationDate)
        {
            DateOnly periodStart = DateOnly.FromDateTime(PriceCalculator.GetPreviousMonthStart(calculationDate));
            DateOnly periodEnd = periodStart.AddMonths(1);

            using var context = new ShoeStoreDbContext();

            HashSet<int> orderedProductIds = context.OrderItems
                .Where(item => item.Order.OrderDate >= periodStart && item.Order.OrderDate < periodEnd)
                .Select(item => item.StockItem.ProductId)
                .ToHashSet();

            return context.Products
                .Include(product => product.Subcategory.Category)
                .Include(product => product.Manufacturer)
                .Include(product => product.StockItems)
                .OrderBy(product => product.ProductId)
                .AsEnumerable()
                .Select(product => CreateCard(product, orderedProductIds.Contains(product.ProductId)))
                .ToList();
        }

        private ProductCard CreateCard(Models.Product product, bool hasOrders)
        {
            return new ProductCard
            {
                ProductId = product.ProductId,
                Description = product.Description,
                ImageUri = GetImageUri(product.ImageFile),
                Category = product.Subcategory.Category.Name,
                Name = product.Name,
                Manufacturer = product.Manufacturer.Name,
                Composition = product.Composition,
                BasePrice = product.Price,
                Price = PriceCalculator.GetPrice(product.Price, hasOrders),
                TotalQuantity = product.StockItems.Sum(item => item.Quantity)
            };
        }

        private Uri GetImageUri(string? imageFile)
        {
            if (!string.IsNullOrWhiteSpace(imageFile))
            {
                Uri uri = CreateResourceUri(imageFile);
                if (ResourceExists(uri))
                {
                    return uri;
                }
            }
            return CreateResourceUri("picture.png");
        }

        private Uri CreateResourceUri(string fileName)
        {
            return new Uri($"pack://application:,,,/Images/{fileName}", UriKind.Absolute);
        }

        private bool ResourceExists(Uri uri)
        {
            try
            {
                using Stream? stream = Application.GetResourceStream(uri)?.Stream;
                return stream != null;
            }
            catch (IOException)
            {
                return false;
            }
        }
    }
}
