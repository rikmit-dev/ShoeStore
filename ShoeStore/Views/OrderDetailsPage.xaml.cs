using ShoeStore.Data;
using ShoeStore.Services;
using ShoeStore.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ShoeStore.Views
{
    public partial class OrderDetailsPage : Page
    {
        private readonly int _orderId;

        public OrderDetailsPage(int orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            AdminWrapPanel.Visibility = Session.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
            OrderDatePicker.DisplayDateEnd = DateTime.Today;
            Loaded += OrderDetailsPage_Loaded;
        }

        private void OrderDetailsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrder();
        }

        private void LoadOrder()
        {
            try
            {
                using var context = new ShoeStoreDbContext();
                var order = context.Orders
                    .Where(o => o.OrderId == _orderId)
                    .Select(o => new { o.OrderDate, o.User.LastName, o.User.FirstName, o.User.Patronymic })
                    .SingleOrDefault();
                if (order == null)
                {
                    AdminWrapPanel.IsEnabled = false;
                    Messages.Error("Заказ не найден. Вернитесь к списку кнопкой «Назад».");
                    return;
                }
                List<OrderItemRow> items = context.OrderItems
                    .Where(item => item.OrderId == _orderId)
                    .Select(item => new OrderItemRow
                    {
                        OrderItemId = item.OrderItemId,
                        Product = item.StockItem.Product.Name,
                        Manufacturer = item.StockItem.Product.Manufacturer.Name,
                        Size = item.StockItem.Size.Value,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice
                    })
                    .ToList();
                OrderDatePicker.SelectedDate = order.OrderDate.ToDateTime(TimeOnly.MinValue);
                InfoTextBlock.Text = $"Заказ № {_orderId} от {order.OrderDate:dd.MM.yyyy}, клиент: {order.LastName} {order.FirstName} {order.Patronymic}";
                OrderItemsDataGrid.ItemsSource = items;
                TotalTextBlock.Text = $"Итого: {items.Sum(item => item.Total):N2} ₽";
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
        }

        private void OrderDatePicker_DateValidationError(object sender, DatePickerDateValidationErrorEventArgs e)
        {
            Messages.Warning($"«{e.Text}» не является датой. Введите дату в формате ДД.ММ.ГГГГ или выберите её в календаре.");
        }

        private void SaveDateButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrderDatePicker.SelectedDate is not DateTime date || date > DateTime.Today)
            {
                Messages.Warning("Укажите дату заказа не позже сегодняшней.");
                return;
            }
            Execute(() => new OrderService().ChangeDate(_orderId, DateOnly.FromDateTime(date)));
        }

        private void DeleteItemButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrderItemsDataGrid.SelectedItem is not OrderItemRow item)
            {
                Messages.Warning("Выберите позицию в таблице.");
                return;
            }
            if (Messages.Confirm($"Удалить «{item.Product}» из заказа? Отменить это действие нельзя."))
            {
                Execute(() => new OrderService().DeleteItem(item.OrderItemId));
            }
        }

        private void Execute(Action action)
        {
            if (!Session.IsAdmin)
            {
                Messages.Warning("Редактировать заказы может только администратор.");
                return;
            }
            try
            {
                action();
                Messages.Info("Изменения сохранены.");
            }
            catch (InvalidOperationException exception)
            {
                Messages.Error(exception.Message);
            }
            catch (Exception exception)
            {
                Messages.DatabaseError(exception);
            }
            LoadOrder();
        }
    }
}
