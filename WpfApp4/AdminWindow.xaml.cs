// AdminWindow.xaml.cs
using Microsoft.Data.Sqlite;
using WpfApp4.Models;
using WpfApp4.Services;
using System.Windows;
using System.Data;

namespace WpfApp4
{
    public partial class AdminWindow : Window
    {
        private readonly Models.User _admin;

        public AdminWindow(Models.User admin)
        {
            InitializeComponent();
            _admin = admin;
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = new List<Product>();
            using var conn = DatabaseService.GetConnection();
            conn.Open();
            using var cmd = new SqliteCommand("SELECT * FROM Products", conn);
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

        private void ProductsGrid_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            var enabled = ProductsGrid.SelectedItem != null;
            EditButton.IsEnabled = enabled;
            DeleteButton.IsEnabled = enabled;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var product = new Product
            {
                Name = "Новый товар",
                Price = 0,
                Stock = 0,
                Category = "Процессоры"
            };
            var products = (List<Product>)ProductsGrid.ItemsSource;
            products.Add(product);
            ProductsGrid.ItemsSource = null;
            ProductsGrid.ItemsSource = products;
            ProductsGrid.SelectedItem = product;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product == null) return;

            try
            {
                using var conn = DatabaseService.GetConnection();
                conn.Open();
                SqliteCommand cmd;

                if (product.Id == 0) // новый
                {
                    cmd = new SqliteCommand(@"
                        INSERT INTO Products (Name, Description, Price, Stock, Category)
                        VALUES (@n, @d, @p, @s, @c)", conn);
                }
                else
                {
                    cmd = new SqliteCommand(@"
                        UPDATE Products SET Name=@n, Description=@d, Price=@p, Stock=@s, Category=@c
                        WHERE Id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", product.Id);
                }

                cmd.Parameters.AddWithValue("@n", product.Name);
                cmd.Parameters.AddWithValue("@d", product.Description ?? "");
                cmd.Parameters.AddWithValue("@p", (double)product.Price);
                cmd.Parameters.AddWithValue("@s", product.Stock);
                cmd.Parameters.AddWithValue("@c", product.Category ?? "Другое");

                cmd.ExecuteNonQuery();
                LoadProducts();
                MessageBox.Show("Сохранено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsGrid.SelectedItem as Product;
            if (product?.Id > 0 && MessageBox.Show($"Удалить '{product.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    using var conn = DatabaseService.GetConnection();
                    conn.Open();
                    using var cmd = new SqliteCommand("DELETE FROM Products WHERE Id = @id", conn);
                    cmd.Parameters.AddWithValue("@id", product.Id);
                    cmd.ExecuteNonQuery();
                    LoadProducts();
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}