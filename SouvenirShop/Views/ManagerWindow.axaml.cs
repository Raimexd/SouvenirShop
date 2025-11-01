using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using SouvenirShop.Models; // Используем модели
using SouvenirShop.Services;
using System.Linq;

namespace SouvenirShop
{
    public partial class ManagerWindow : Window
    {
        public ManagerWindow()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void LoadOrders()
        {
            // Здесь используем DbContext, загружая связанные сущности (Customer и OrderStatus)
            OrdersGrid.ItemsSource = AppDataContext.DbContext.Orders
                .Include(o => o.Customer)
                .Include(o => o.Status)
                .OrderByDescending(o => o.OrderDate)
                .ToList();
        }

        private async void ConfirmOrder_Click(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            // Проверка, что CommandParameter является числом
            if (button.CommandParameter is not int orderId) return;

            var order = await AppDataContext.DbContext.Orders.FindAsync(orderId);
            if (order == null) return;

            // Ищем статус по имени в таблице OrderStatuses (КОРРЕКЦИЯ: OrderStatuses - это DbSet в DbContext)
            var completedStatus = await AppDataContext.DbContext.Orderstatuses
                                      .FirstAsync(s => s.StatusName == "Выполнен");

            order.StatusId = completedStatus.StatusId;

            // Проверка на null для CurrentEmployee (КОРРЕКЦИЯ: Использование оператора ?. и null-проверка)
            if (AppDataContext.CurrentEmployee != null)
            {
                order.EmployeeId = AppDataContext.CurrentEmployee.EmployeeId;
            }
            // Если CurrentEmployee null, это критическая ошибка (сотрудник не вошел).

            // TODO: Логика уменьшения запасов

            await AppDataContext.DbContext.SaveChangesAsync();
            LoadOrders(); // Обновляем грид
        }

        private async void CancelOrder_Click(object? sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            if (button.CommandParameter is not int orderId) return;

            var order = await AppDataContext.DbContext.Orders.FindAsync(orderId);
            if (order == null) return;

            // Ищем статус по имени в таблице OrderStatuses (КОРРЕКЦИЯ)
            var cancelledStatus = await AppDataContext.DbContext.Orderstatuses
                                      .FirstAsync(s => s.StatusName == "Отменен");

            order.StatusId = cancelledStatus.StatusId;

            if (AppDataContext.CurrentEmployee != null)
            {
                order.EmployeeId = AppDataContext.CurrentEmployee.EmployeeId;
            }

            // ВАЖНО: Возвращаем товары на склад (КОРРЕКЦИЯ: OrderItems - это DbSet)
            var orderItems = AppDataContext.DbContext.Orderitems
                               .Where(oi => oi.OrderId == orderId).ToList(); // .ToList() для выполнения запроса

            foreach (var item in orderItems)
            {
                var product = await AppDataContext.DbContext.Products.FindAsync(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity += item.Quantity;
                }
            }

            await AppDataContext.DbContext.SaveChangesAsync();
            LoadOrders();
        }
    }
}