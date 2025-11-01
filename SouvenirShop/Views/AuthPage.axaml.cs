using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using SouvenirShop.Services; 
using System.Linq;
using SouvenirShop.Data;

namespace SouvenirShop.Views
{
    public partial class AuthPage : UserControl
    {
        private readonly MainWindow _mainWindow; // Ссылка на главное окно для навигации

        public AuthPage()
        {
            InitializeComponent();
        }

        public AuthPage(MainWindow mainWindow) : this()
        {
            _mainWindow = mainWindow;
        }

        private async void Login_Click(object? sender, RoutedEventArgs e)
        {
            string username = tbUsername.Text ?? string.Empty;
            string password = tbPassword.Text ?? string.Empty;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                // Тут лучше использовать кастомное диалоговое окно
                System.Diagnostics.Debug.WriteLine("Введите логин и пароль");
                return;
            }

            try
            {
                if (rbEmployee.IsChecked == true) // Вход для сотрудника
                {
                    var employee = await AppDataContext.DbContext.Employees
                        .Include(emp => emp.Role) // Загружаем связанную роль
                        .FirstOrDefaultAsync(emp => emp.Login == username && emp.Password == password); // Упрощенная проверка пароля

                    if (employee != null)
                    {
                        AppDataContext.CurrentEmployee = employee;
                        AppDataContext.CurrentRole = employee.Role.RoleName;

                        // В зависимости от роли, открываем нужное окно
                        if (AppDataContext.CurrentRole == "Admin")
                        {
                            _mainWindow.ShowWindow(new AdminWindow());
                        }
                        else if (AppDataContext.CurrentRole == "Manager")
                        {
                            _mainWindow.ShowWindow(new ManagerWindow());
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Сотрудник не найден");
                    }
                }
                else // Вход для клиента
                {
                    var customer = await AppDataContext.DbContext.Customers
                        .FirstOrDefaultAsync(c => c.Email == username && c.Password == password);

                    if (customer != null)
                    {
                        AppDataContext.CurrentCustomer = customer;
                        AppDataContext.CurrentRole = "Client";

                        // Переходим на страницу клиента в том же окне
                        _mainWindow.NavigateTo(new AuthPage(_mainWindow));
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Клиент не найден");
                    }
                }
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка входа: {ex.Message}");
            }
        }

        private void Register_Click(object? sender, RoutedEventArgs e)
        {
            // Переход на страницу регистрации
            _mainWindow.NavigateTo(new RegistrationPage(_mainWindow));
        }
    }
}