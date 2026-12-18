using CosmoLozha.Helpers;
using Salon;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (name == "" || phone == "" || login == "" || password == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (DB.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Такой логин уже существует.");
                return;
            }

            Users user = new Users
            {
                FullName = name,
                Phone = phone,
                Login = login,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = "Клиент",
                IsActive = true
            };

            DB.Context.Users.Add(user);
            DB.Context.SaveChanges();
            MessageBox.Show("Регистрация завершена. Теперь можно войти.");
            NavigationService.Navigate(new LoginPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService.Navigate(new HomePage());
        }
    }
}
