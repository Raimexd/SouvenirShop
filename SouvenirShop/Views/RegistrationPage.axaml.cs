using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;
using SouvenirShop.Models;
using SouvenirShop.Services;
using System.Linq;


namespace SouvenirShop.Views
{
    public partial class RegistrationPage : UserControl
    {
        private readonly MainWindow _mainWindow;

        public RegistrationPage()
        {
            InitializeComponent();
        }

        public RegistrationPage(MainWindow mainWindow) : this()
        {
            _mainWindow = mainWindow;
        }

        private async void Register_Click(object? sender, RoutedEventArgs e)
        {
            tbError.Text = ""; 

            var firstName = tbFirstName.Text;
            var lastName = tbLastName.Text;
            var email = tbEmail.Text;
            var phone = tbPhone.Text;
            var password = tbPassword.Text;
            var confirmPassword = tbConfirmPassword.Text;


            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                tbError.Text = "Все поля (кроме телефона) обязательны для заполнения.";
                return;
            }

 
            if (password != confirmPassword)
            {
                tbError.Text = "Пароли не совпадают.";
                return;
            }


            if (await AppDataContext.DbContext.Customers.AnyAsync(c => c.Email == email))
            {
                tbError.Text = "Этот email уже используется.";
                return;
            }

            try
            {
                var newCustomer = new Customer
                {
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Phone = phone,
                    Password = password, 
                    BonusPoints = 0 
                };


                AppDataContext.DbContext.Set<Customer>().Add(newCustomer);

                await AppDataContext.DbContext.SaveChangesAsync();


                tbError.Text = "Регистрация прошла успешно! Теперь вы можете войти.";

                _mainWindow.NavigateTo(new AuthPage(_mainWindow));
            }
            catch (System.Exception ex)
            {
                tbError.Text = $"Ошибка при регистрации: {ex.Message}";
            }
        }

        private void Back_Click(object? sender, RoutedEventArgs e)
        {

            _mainWindow.NavigateTo(new AuthPage(_mainWindow));
        }
    }
}