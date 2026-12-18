using CosmoLozha.Data;
using CosmoLozha.Helpers;
using Salon;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();

            if (Session.CurrentUser == null ||
                Session.CurrentUser.Role != "Администратор")
            {
                MessageBox.Show("Доступ только для администратора.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            LoadUsers();
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = DB.Context.Users.Select(u => new
            {
                u.UserId,
                u.FullName,
                u.Phone,
                u.Login,
                u.Role,
                u.IsActive
            }).ToList();
        }

        private void Add_Click(
            object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string phone = PhoneBox.Text.Trim();
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (name == "" || phone == "" ||
                login == "" || password == "" ||
                RoleBox.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (DB.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Логин уже занят.");
                return;
            }

            string role =
                ((ComboBoxItem)RoleBox.SelectedItem).Content.ToString();

            Users user = new Users
            {
                FullName = name,
                Phone = phone,
                Login = login,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = role,
                IsActive = true
            };

            DB.Context.Users.Add(user);
            DB.Context.SaveChanges();

            NameBox.Clear();
            PhoneBox.Clear();
            LoginBox.Clear();
            PasswordBox.Clear();

            LoadUsers();

            MessageBox.Show("Пользователь добавлен.");
        }

        private void ChangeRole_Click(
            object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem == null ||
                RoleBox.SelectedItem == null)
                return;

            dynamic row = UsersGrid.SelectedItem;

            Users user =
                DB.Context.Users.Find((int)row.UserId);

            if (user != null)
            {
                user.Role =
                    ((ComboBoxItem)RoleBox.SelectedItem)
                    .Content.ToString();

                DB.Context.SaveChanges();
                LoadUsers();
            }
        }

        private void Toggle_Click(
            object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem == null)
                return;

            dynamic row = UsersGrid.SelectedItem;

            Users user =
                DB.Context.Users.Find((int)row.UserId);

            if (user == null)
                return;

            if (Session.CurrentUser.UserId == user.UserId)
            {
                MessageBox.Show(
                    "Нельзя заблокировать самого себя.");
                return;
            }

            user.IsActive = !user.IsActive;

            DB.Context.SaveChanges();
            LoadUsers();
        }

        private void Back_Click(
            object sender, RoutedEventArgs e)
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