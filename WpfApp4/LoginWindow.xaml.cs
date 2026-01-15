// LoginWindow.xaml.cs
using WpfApp4.Models;
using WpfApp4.Services;
using System.Windows;
using System.Windows.Controls;
using WpfApp4;

namespace WpfApp4
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var username = UsernameBox.Text.Trim();
            var password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Заполните все поля";
                return;
            }

            var user = AuthService.Login(username, password);
            if (user != null)
            {
                if (user.IsAdmin)
                    new AdminWindow(user).Show();
                else
                    new UserWindow(user).Show();
                Close();
            }
            else
            {
                ErrorText.Text = "Неверный логин или пароль";
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}