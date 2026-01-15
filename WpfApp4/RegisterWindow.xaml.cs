// RegisterWindow.xaml.cs
using System.Windows;
using System.Windows.Controls;
using WpfApp4;

namespace WpfApp4
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            var u = UsernameBox.Text.Trim();
            var p = PasswordBox.Password;
            var cp = ConfirmPasswordBox.Password;

            if (u.Length < 3)
            {
                ErrorText.Text = "Логин должен быть от 3 символов";
                return;
            }
            if (p.Length < 4)
            {
                ErrorText.Text = "Пароль должен быть от 4 символов";
                return;
            }
            if (p != cp)
            {
                ErrorText.Text = "Пароли не совпадают";
                return;
            }

            if (Services.AuthService.Register(u, p))
            {
                MessageBox.Show("Регистрация успешна! Теперь войдите.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                new LoginWindow().Show();
                Close();
            }
            else
            {
                ErrorText.Text = "Логин уже занят";
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            new MainWindow().Show();
            Close();
        }
    }
}