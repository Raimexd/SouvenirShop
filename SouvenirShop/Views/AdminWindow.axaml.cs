using Avalonia.Controls;
using Avalonia.Interactivity;
using SouvenirShop.Data;
using SouvenirShop.Services;
using System.Linq;

namespace SouvenirShop
{
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            // ????????? ?????? ? ???????
            ProductsGrid.ItemsSource = AppDataContext.DbContext.Products.ToList();
            EmployeesGrid.ItemsSource = AppDataContext.DbContext.Employees.ToList();
        }

        // --- ?????? ??? ?????????? ???????? ---

        private void AddProduct_Click(object? sender, RoutedEventArgs e)
        {
            // ????????? ???? ??????????/?????????????? (????? ???????)
            // var productWindow = new AddEditProductWindow();
            // productWindow.ShowDialog(this);
            // LoadData(); // ????????? ???? ????? ????????
        }

        private void EditProduct_Click(object? sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsGrid.SelectedItem as Product;
            if (selectedProduct == null) return;

            // var productWindow = new AddEditProductWindow(selectedProduct);
            // productWindow.ShowDialog(this);
            // LoadData();
        }

        private async void DeleteProduct_Click(object? sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsGrid.SelectedItem as Product;
            if (selectedProduct == null) return;

            // ????? ????? ?????????? ???? ?????????????

            AppDataContext.DbContext.Products.Remove(selectedProduct);
            await AppDataContext.DbContext.SaveChangesAsync();
            LoadData();
        }
    }
}