using CosmoLozha.Data;
using CosmoLozha.Helpers;
using CosmoLozha;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            ErrorText.Text = "";

            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Заполните все поля.";
                return;
            }

            try
            {
                string passwordHash =
                    PasswordHelper.HashPassword(password);

                var user = DB.Context.Users.FirstOrDefault(u =>
                    u.Login == login && u.IsActive);

                if (user == null ||
                    user.PasswordHash != passwordHash)
                {
                    ErrorText.Text = "Неверный логин или пароль.";
                    return;
                }

                Session.CurrentUser = user;

                NavigationService.Navigate(
                    new RolePage(user.Role));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при авторизации: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService.Navigate(new HomePage());
            }
        }
    }
}