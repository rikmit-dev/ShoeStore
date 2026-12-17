using ShoeStore.Data;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore.Views
{
    public partial class ProductPage : Page
    {
        private readonly int _productId;

        public ProductPage(int productId)
        {
            InitializeComponent();
            _productId = productId;
            Loaded += ProductPage_Loaded;
        }

        private void ProductPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProduct();
        }

        private void LoadProduct()
        {
            try
            {
                ProductCard? product = new CatalogService()
                    .GetProducts(DateTime.Today)
                    .FirstOrDefault(card => card.ProductId == _productId);
                if (product == null)
                {
                    Messages.Error("Товар не найден. Вернитесь в каталог кнопкой «Назад» и выберите другой.");
                    AddToCartButton.IsEnabled = false;
                    return;
                }
                DataContext = product;
                using var context = new ShoeStoreDbContext();
                var stocks = context.StockItems
                    .Where(stock => stock.ProductId == _productId)
                    .OrderBy(stock => stock.Size.Value)
                    .Select(stock => new { stock.StockItemId, Size = stock.Size.Value, stock.Quantity })
                    .ToList();
                SizeRangeTextBlock.Text = "Размерный ряд: " + string.Join("; ", stocks.Select(stock => stock.Size.ToString("0.#")));
                // Пары, уже лежащие в заказе, повторно выбрать нельзя
                List<SizeOption> options = stocks
                    .Select(stock => new SizeOption
                    {
                        StockItemId = stock.StockItemId,
                        Size = stock.Size,
                        Stock = stock.Quantity,
                        Free = stock.Quantity - Session.Cart
                            .Where(item => item.StockItemId == stock.StockItemId)
                            .Sum(item => item.Quantity)
                    })
                    .Where(option => option.Free > 0)
                    .ToList();
                SizeComboBox.ItemsSource = options;
                SizeComboBox.SelectedIndex = options.Count > 0 ? 0 : -1;
                AddToCartButton.IsEnabled = options.Count > 0;
                HintTextBlock.Text = options.Count > 0 ? string.Empty : "Свободных размеров нет. Выберите другую модель.";
            }
            catch (Exception exception)
            {
                AddToCartButton.IsEnabled = false;
                Messages.DatabaseError(exception);
            }
        }

        private void QuantityTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsAsciiDigit);
            HintTextBlock.Text = e.Handled ? "Можно вводить только цифры." : string.Empty;
        }

        private void QuantityTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // Пробел не проходит через PreviewTextInput
            e.Handled = e.Key == Key.Space;
        }

        private void QuantityTextBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            string text = e.DataObject.GetData(typeof(string)) as string ?? string.Empty;
            if (!text.All(char.IsAsciiDigit))
            {
                e.CancelCommand();
                HintTextBlock.Text = "Вставить можно только число.";
            }
        }

        private void AddToCartButton_Click(object sender, RoutedEventArgs e)
        {
            if (SizeComboBox.SelectedItem is not SizeOption option || DataContext is not ProductCard product)
            {
                Messages.Warning("Выберите размер из списка.");
                return;
            }
            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 1 || quantity > option.Free)
            {
                Messages.Warning($"Неверное количество. Введите целое число от 1 до {option.Free}.");
                return;
            }
            CartItem? item = Session.Cart.FirstOrDefault(cartItem => cartItem.StockItemId == option.StockItemId);
            if (item == null)
            {
                item = new CartItem
                {
                    StockItemId = option.StockItemId,
                    Name = product.Name,
                    Size = option.Size,
                    Price = product.Price
                };
                Session.Cart.Add(item);
            }
            item.Quantity += quantity;
            item.Available = option.Stock;
            ((MainWindow)Window.GetWindow(this)).UpdateHeader();
            Messages.Info("Товар добавлен в заказ. Откройте «Заказ», чтобы подтвердить его, или продолжите выбор.");
            QuantityTextBox.Text = "1";
            LoadProduct();
        }
    }
}
