using ShoeStore.Models;
using ShoeStore.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ShoeStore.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new LoginPage());
        }

        public void UpdateHeader()
        {
            User? user = Session.CurrentUser;
            UserTextBlock.Text = user == null ? string.Empty : $"{user.LastName} {user.FirstName} {user.Patronymic}";
            CartButton.Content = $"Заказ ({Session.Cart.Sum(item => item.Quantity)})";
            bool showCart = user != null && MainFrame.Content is not CartPage && MainFrame.Content is not LoginPage;
            CartButton.Visibility = showCart ? Visibility.Visible : Visibility.Collapsed;
            bool showOrders = Session.IsStaff && MainFrame.Content is not OrdersPage && MainFrame.Content is not LoginPage;
            OrdersButton.Visibility = showOrders ? Visibility.Visible : Visibility.Collapsed;

            BackButton.Visibility = MainFrame.Content is LoginPage ? Visibility.Collapsed : Visibility.Visible;
        }

        private void MainFrame_Navigated(object sender, NavigationEventArgs e)
        {
            if (e.Content is LoginPage)
            {
                Session.CurrentUser = null;
                Session.Cart.Clear();
            }
            if (e.Content is Page page)
            {
                Title = page.Title;
                HeaderTextBlock.Text = page.Title.Replace("Чудо Обувь — ", string.Empty);
            }
            UpdateHeader();
        }

        private void OrdersButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage());
        }

        private void CartButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат из каталога на страницу входа означает выход из системы
            if (MainFrame.Content is CatalogPage { IsStartPage: true } && Session.Cart.Count > 0 &&
                !Messages.Confirm("Выйти из системы? Неподтверждённый заказ будет удалён."))
            {
                return;
            }
            if (MainFrame.CanGoBack)
            {
                MainFrame.GoBack();
            }
        }
    }
}
