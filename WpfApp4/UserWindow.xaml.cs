// UserWindow.xaml.cs
using Microsoft.Data.Sqlite;
using WpfApp4.Models;
using WpfApp4.Services;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using WpfApp4;
using WpfApp4.Models;
using System.Data;

namespace WpfApp4
{
    public partial class UserWindow : Window
    {
        private readonly User _currentUser;
        private Product? _selectedProduct;

        public UserWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            UsernameText.Text = user.Username;
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = new List<Product>();
            using var conn = DatabaseService.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Products WHERE Stock > 0", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                products.Add(new Product
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Description = reader.IsDBNull("Description") ? "" : reader.GetString("Description"),
                    Price = (decimal)reader.GetDouble("Price"),
                    Stock = reader.GetInt32("Stock"),
                    Category = reader.IsDBNull("Category") ? "Другое" : reader.GetString("Category")
                });
            }
            ProductsGrid.ItemsSource = products;
        }

        private void ProductsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedProduct = ProductsGrid.SelectedItem as Product;
            BuyClick.IsEnabled = _selectedProduct != null;
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(QuantityBox.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedProduct == null || qty > _selectedProduct.Stock)
            {
                MessageBox.Show("Недостаточно товара на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();

                // Вставить заказ
                using var cmd = new SqliteCommand(@"
                    INSERT INTO Orders (UserId, ProductId, Quantity, OrderDate)
                    VALUES (@uid, @pid, @q, @d)", conn);
                cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
                cmd.Parameters.AddWithValue("@pid", _selectedProduct.Id);
                cmd.Parameters.AddWithValue("@q", qty);
                cmd.Parameters.AddWithValue("@d", DateTime.Now);
                cmd.ExecuteNonQuery();

                // Обновить остаток
                using var upd = new SqliteCommand("UPDATE Products SET Stock = Stock - @q WHERE Id = @id", conn);
                upd.Parameters.AddWithValue("@q", qty);
                upd.Parameters.AddWithValue("@id", _selectedProduct.Id);
                upd.ExecuteNonQuery();

                MessageBox.Show($"Заказ оформлен: {_selectedProduct.Name} ×{qty}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadProducts(); // обновить остатки
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new Window
            {
                Title = "Мои заказы",
                Width = 600,
                Height = 400,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var grid = new DataGrid
            {
                AutoGenerateColumns = false,
                IsReadOnly = true
            };

            grid.Columns.Add(new DataGridTextColumn { Header = "Товар", Binding = new System.Windows.Data.Binding("ProductName") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Кол-во", Binding = new System.Windows.Data.Binding("Quantity") });
            grid.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new System.Windows.Data.Binding("OrderDate") { StringFormat = "g" } });

            var orders = new List<dynamic>();
            using var conn = DatabaseService.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand(@"
                SELECT p.Name AS ProductName, o.Quantity, o.OrderDate
                FROM Orders o
                JOIN Products p ON o.ProductId = p.Id
                WHERE o.UserId = @uid
                ORDER BY o.OrderDate DESC", conn);
            cmd.Parameters.AddWithValue("@uid", _currentUser.Id);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new
                {
                    ProductName = reader.GetString("ProductName"),
                    Quantity = reader.GetInt32("Quantity"),
                    OrderDate = reader.GetDateTime("OrderDate")
                });
            }

            grid.ItemsSource = orders;
            ordersWindow.Content = grid;
            ordersWindow.ShowDialog();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}