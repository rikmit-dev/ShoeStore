using ShoeStore.Data;
using ShoeStore.Services;
using System.Windows;
using System.Windows.Controls;

namespace ShoeStore.Views
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            Refresh();
            LoadClients();
        }

        // Менеджер и администратор оформляют заказ на выбранного клиента
        private void LoadClients()
        {
            ClientWrapPanel.Visibility = Session.IsStaff ? Visibility.Visible : Visibility.Collapsed;
            if (!Session.IsStaff)
            {
                return;
            }
            try
            {
                using var context = new ShoeStoreDbContext();
                ClientComboBox.ItemsSource = context.Users
                    .Where(user => user.Role.Name == "Авторизованный пользователь")
                    .OrderBy(user => user.LastName)
                    .Select(user => new { Id = user.UserId, Name = user.LastName + " " + user.FirstName + " " + user.Patronymic })
                    .ToList();
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
        }

        private void Refresh()
        {
            CartDataGrid.ItemsSource = Session.Cart.ToList();
            TotalTextBlock.Text = $"Итого: {Session.Cart.Sum(item => item.Total):N2} ₽";
            (Application.Current.MainWindow as MainWindow)?.UpdateHeader();
        }

        private CartItem? GetSelected()
        {
            if (CartDataGrid.SelectedItem is CartItem item)
            {
                return item;
            }
            Messages.Warning("Сначала выберите позицию в таблице.");
            return null;
        }

        private void DecreaseQuantityButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeQuantity(-1);
        }

        private void IncreaseQuantityButton_Click(object sender, RoutedEventArgs e)
        {
            ChangeQuantity(1);
        }

        private void ChangeQuantity(int delta)
        {
            CartItem? item = GetSelected();
            if (item == null)
            {
                return;
            }
            int quantity = item.Quantity + delta;
            if (quantity < 1 || quantity > item.Available)
            {
                Messages.Warning($"Количество должно быть от 1 до {item.Available}. Чтобы убрать товар, нажмите «Удалить позицию».");
                return;
            }
            item.Quantity = quantity;
            Refresh();
            CartDataGrid.SelectedItem = item;
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            CartItem? item = GetSelected();
            if (item != null && Messages.Confirm($"Удалить «{item.Name}» из заказа?"))
            {
                Session.Cart.Remove(item);
                Refresh();
            }
        }

        private void CancelOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (Messages.Confirm("Отменить заказ? Все позиции будут удалены без возможности восстановления."))
            {
                Session.Cart.Clear();
                Refresh();
                NavigationService.GoBack();
            }
        }

        private void ConfirmOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null || Session.Cart.Count == 0)
            {
                Messages.Warning("Заказ пуст. Вернитесь в каталог и добавьте товары.");
                return;
            }
            int clientId = Session.CurrentUser.UserId;
            if (Session.IsStaff)
            {
                if (ClientComboBox.SelectedValue is not int selectedId)
                {
                    Messages.Warning("Выберите клиента из списка над таблицей.");
                    return;
                }
                clientId = selectedId;
            }
            if (!Messages.Confirm("Оформить заказ? После подтверждения изменить его будет нельзя."))
            {
                return;
            }
            try
            {
                new OrderService().PlaceOrder(clientId, Session.Cart);
            }
            catch (InvalidOperationException exception)
            {
                Messages.Error(exception.Message);
                return;
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
                return;
            }
            Session.Cart.Clear();
            Refresh();
            Messages.Info("Заказ оформлен.");
            NavigationService.GoBack();
        }
    }
}
