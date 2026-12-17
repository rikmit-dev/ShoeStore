using Microsoft.EntityFrameworkCore;
using ShoeStore.Data;
using ShoeStore.Models;

namespace ShoeStore.Services
{
    public class OrderService
    {
        public void PlaceOrder(int userId, List<CartItem> cart)
        {
            using var context = new ShoeStoreDbContext();
            // Заказ и списание остатков сохраняются вместе или не сохраняются совсем
            using var transaction = context.Database.BeginTransaction();
            Order order = new Order
            {
                UserId = userId,
                OrderDate = DateOnly.FromDateTime(DateTime.Today)
            };

            foreach (CartItem item in cart)
            {
                // Остаток проверяется в самом запросе: его мог уменьшить другой пользователь
                int updated = context.StockItems
                    .Where(stock => stock.StockItemId == item.StockItemId && stock.Quantity >= item.Quantity)
                    .ExecuteUpdate(setters => setters.SetProperty(stock => stock.Quantity, stock => stock.Quantity - item.Quantity));
                if (updated == 0)
                {
                    throw new InvalidOperationException($"Товара «{item.Name}», размер {item.Size:0.#}, уже нет в нужном количестве. Удалите позицию и добавьте её заново.");
                }
                order.OrderItems.Add(new OrderItem
                {
                    StockItemId = item.StockItemId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Price
                });
            }

            context.Orders.Add(order);
            context.SaveChanges();
            transaction.Commit();
        }

        public void DeleteOrder(int orderId)
        {
            using var context = new ShoeStoreDbContext();
            using var transaction = context.Database.BeginTransaction();
            Order order = context.Orders
                .Include(o => o.OrderItems)
                .SingleOrDefault(o => o.OrderId == orderId)
                ?? throw new InvalidOperationException("Заказ уже удалён. Обновите список, открыв его заново.");
            foreach (OrderItem item in order.OrderItems)
            {
                ReturnToStock(context, item);
            }
            context.OrderItems.RemoveRange(order.OrderItems);
            context.Orders.Remove(order);
            context.SaveChanges();
            transaction.Commit();
        }

        public void DeleteItem(int orderItemId)
        {
            using var context = new ShoeStoreDbContext();
            using var transaction = context.Database.BeginTransaction();
            OrderItem item = context.OrderItems.SingleOrDefault(i => i.OrderItemId == orderItemId)
                ?? throw new InvalidOperationException("Позиция уже удалена. Откройте заказ заново.");
            if (context.OrderItems.Count(i => i.OrderId == item.OrderId) == 1)
            {
                throw new InvalidOperationException("Это последняя позиция. Чтобы убрать её, удалите весь заказ в списке заказов.");
            }
            ReturnToStock(context, item);
            context.OrderItems.Remove(item);
            context.SaveChanges();
            transaction.Commit();
        }

        public void ChangeDate(int orderId, DateOnly date)
        {
            using var context = new ShoeStoreDbContext();
            int updated = context.Orders
                .Where(order => order.OrderId == orderId)
                .ExecuteUpdate(setters => setters.SetProperty(order => order.OrderDate, date));
            if (updated == 0)
            {
                throw new InvalidOperationException("Заказ не найден. Возможно, его уже удалили.");
            }
        }

        private void ReturnToStock(ShoeStoreDbContext context, OrderItem item)
        {
            context.StockItems
                .Where(stock => stock.StockItemId == item.StockItemId)
                .ExecuteUpdate(setters => setters.SetProperty(stock => stock.Quantity, stock => stock.Quantity + item.Quantity));
        }
    }
}
