using ShoeStore.Data;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore.Views
{
    public partial class CatalogPage : Page
    {
        private const string AllCategories = "Все категории";
        private List<ProductCard> _products = new List<ProductCard>();

        // true, если «Назад» из каталога ведёт на страницу входа
        public bool IsStartPage { get; }

        public CatalogPage(bool isStartPage = true)
        {
            IsStartPage = isStartPage;
            InitializeComponent();
            SortComboBox.ItemsSource = new[] { "Без сортировки", "По возрастанию", "По убыванию" };
            SortComboBox.SelectedIndex = 0;
            // Loaded срабатывает и при возврате назад, поэтому остатки всегда актуальны
            Loaded += CatalogPage_Loaded;
        }

        private void CatalogPage_Loaded(object sender, RoutedEventArgs e)
        {
            FilterWrapPanel.Visibility = Session.CurrentUser == null ? Visibility.Collapsed : Visibility.Visible;
            try
            {
                using var context = new ShoeStoreDbContext();
                List<string> categories = context.Categories.Select(category => category.Name).ToList();
                categories.Insert(0, AllCategories);
                string selected = CategoryComboBox.SelectedItem as string ?? AllCategories;
                _products = new CatalogService().GetProducts(DateTime.Today);
                CategoryComboBox.ItemsSource = categories;
                CategoryComboBox.SelectedItem = selected;
                ApplyFilters();
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (ProductsListBox == null)
            {
                return;
            }
            // Гостю фильтрация, поиск и сортировка недоступны
            if (Session.CurrentUser == null)
            {
                ProductsListBox.ItemsSource = _products;
                EmptyTextBlock.Visibility = Visibility.Collapsed;
                return;
            }

            IEnumerable<ProductCard> result = _products;
            string search = SearchTextBox.Text.Trim();
            if (search.Length > 0)
            {
                result = result.Where(product =>
                    product.Name.Contains(search, StringComparison.CurrentCultureIgnoreCase) ||
                    product.Description.Contains(search, StringComparison.CurrentCultureIgnoreCase));
            }
            if (CategoryComboBox.SelectedItem is string category && category != AllCategories)
            {
                result = result.Where(product => product.Category == category);
            }
            if (SortComboBox.SelectedIndex == 1)
            {
                result = result.OrderBy(product => product.Price);
            }
            else if (SortComboBox.SelectedIndex == 2)
            {
                result = result.OrderByDescending(product => product.Price);
            }
            List<ProductCard> list = result.ToList();
            ProductsListBox.ItemsSource = list;
            EmptyTextBlock.Visibility = list.Count == 0 && _products.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void ProductsListBoxItem_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not ListBoxItem { DataContext: ProductCard product })
            {
                return;
            }
            if (Session.CurrentUser == null)
            {
                Messages.Info("Оформление заказа доступно после входа. Нажмите «Назад» и введите свой логин.");
                return;
            }
            NavigationService.Navigate(new ProductPage(product.ProductId));
        }
    }
}
