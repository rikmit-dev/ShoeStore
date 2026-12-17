using ShoeStore.Data;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore.Views
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            // Список перечитывается и при возврате на страницу
            Loaded += OrdersPage_Loaded;
        }

        private void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                using var context = new ShoeStoreDbContext();
                OrdersDataGrid.ItemsSource = context.Orders
                    .OrderByDescending(order => order.OrderDate)
                    .Select(order => new OrderRow
                    {
                        OrderId = order.OrderId,
                        OrderDate = order.OrderDate,
                        Client = order.User.LastName + " " + order.User.FirstName + " " + order.User.Patronymic
                    })
                    .ToList();
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
        }

        private void OpenSelected()
        {
            if (OrdersDataGrid.SelectedItem is not OrderRow row)
            {
                Messages.Warning("Выберите заказ в таблице.");
                return;
            }
            NavigationService.Navigate(new OrderDetailsPage(row.OrderId));
        }

        private void OpenOrderButton_Click(object sender, RoutedEventArgs e)
        {
            OpenSelected();
        }

        private void OrdersDataGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem != null)
            {
                OpenSelected();
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (Session.Cart.Count > 0 &&
                !Messages.Confirm("В корзине есть товары от предыдущего заказа. Очистить корзину и начать новый заказ?"))
            {
                return;
            }
            Session.Cart.Clear();
            Messages.Info("Выберите товары в каталоге, затем откройте «Заказ», укажите клиента и подтвердите.");
            NavigationService.Navigate(new CatalogPage(false));
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is not OrderRow row)
            {
                Messages.Warning("Выберите заказ в таблице.");
                return;
            }
            if (!Messages.Confirm($"Удалить заказ № {row.OrderId}? Восстановить его будет нельзя, товары вернутся на склад."))
            {
                return;
            }
            try
            {
                new OrderService().DeleteOrder(row.OrderId);
            }
            catch (InvalidOperationException exception)
            {
                Messages.Error(exception.Message);
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
            LoadOrders();
        }
    }
}
