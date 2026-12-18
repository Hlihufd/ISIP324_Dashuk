using CosmoLozha.Data;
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
            if (Session.CurrentUser == null || Session.CurrentUser.Role != "Администратор")
            {
                MessageBox.Show("Доступ только для администратора.");
                NavigationService.Navigate(new LoginPage());
                return;
            }
            LoadUsers();
        }

        private void LoadUsers()
        {
            UsersGrid.ItemsSource = DB.Context.Users.Select(u => new {
                u.UserId,
                u.FullName,
                u.Phone,
                u.Login,
                u.Role,
                u.IsActive
            }).ToList();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (NameBox.Text.Trim() == "" || PhoneBox.Text.Trim() == "" || LoginBox.Text.Trim() == "" ||
                RoleBox.SelectedItem == null)
            { MessageBox.Show("Заполните данные пользователя."); return; }

            string login = LoginBox.Text.Trim();
            if (DB.Context.Users.Any(u => u.Login == login))
            { MessageBox.Show("Логин уже занят."); return; }

            string password = Microsoft.VisualBasic.Interaction.InputBox("Введите пароль пользователя:", "Пароль");
            if (password == "") return;

            DB.Context.Users.Add(new Users
            {
                FullName = NameBox.Text.Trim(),
                Phone = PhoneBox.Text.Trim(),
                Login = login,
                PasswordHash = CosmoLozha.Helpers.PasswordHelper.HashPassword(password),
                Role = ((ComboBoxItem)RoleBox.SelectedItem).Content.ToString(),
                IsActive = true
            });
            DB.Context.SaveChanges();
            LoadUsers();
        }

        private void ChangeRole_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem == null || RoleBox.SelectedItem == null) return;
            dynamic row = UsersGrid.SelectedItem;
            Users user = DB.Context.Users.Find((int)row.UserId);
            if (user != null) { user.Role = ((ComboBoxItem)RoleBox.SelectedItem).Content.ToString(); DB.Context.SaveChanges(); LoadUsers(); }
        }

        private void Toggle_Click(object sender, RoutedEventArgs e)
        {
            if (UsersGrid.SelectedItem == null) return;
            dynamic row = UsersGrid.SelectedItem;
            Users user = DB.Context.Users.Find((int)row.UserId);
            if (user != null)
            {
                if (Session.CurrentUser.UserId == user.UserId) { MessageBox.Show("Нельзя заблокировать самого себя."); return; }
                user.IsActive = !user.IsActive;
                DB.Context.SaveChanges();
                LoadUsers();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new HomePage());
        }
    }
}
