using CosmoLozha.Data;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class RolePage : Page
    {
        private string role;

        public RolePage(string userRole)
        {
            InitializeComponent();

            role = userRole;

            if (Session.CurrentUser == null)
            {
                RoleTitle.Text = "Нет авторизации";
                UserNameText.Text = "";
                InfoText.Text = "Войдите в аккаунт.";
                return;
            }

            UserNameText.Text = Session.CurrentUser.FullName;

            switch (role)
            {
                case "Клиент":
                    RoleTitle.Text = "Кабинет клиента";
                    InfoText.Text =
                        "Здесь можно просматривать свои записи и заказы.";
                    AppointmentButton.Visibility = Visibility.Visible;
                    ProductsButton.Visibility = Visibility.Visible;
                    break;

                case "Мастер":
                    RoleTitle.Text = "Кабинет мастера";
                    InfoText.Text =
                        "Просмотр записей и управление своими услугами.";
                    break;

                case "Менеджер":
                    RoleTitle.Text = "Панель менеджера";
                    InfoText.Text =
                        "Управление записями, заказами, товарами и услугами.";
                    break;

                case "Администратор":
                    RoleTitle.Text = "Панель администратора";
                    InfoText.Text =
                        "Управление пользователями и их ролями.";
                    break;

                default:
                    RoleTitle.Text = "Личный кабинет";
                    InfoText.Text = "Неизвестная роль пользователя.";
                    break;
            }
        }

        private void OpenCabinet_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            switch (role)
            {
                case "Клиент":
                    NavigationService.Navigate(new ClientAccountPage());
                    break;

                case "Мастер":
                    NavigationService.Navigate(new MasterPage());
                    break;

                case "Менеджер":
                    NavigationService.Navigate(new ManagerPage());
                    break;

                case "Администратор":
                    NavigationService.Navigate(new AdminPage());
                    break;

                default:
                    MessageBox.Show("Раздел для этой роли не найден.");
                    break;
            }
        }

        private void Appointment_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null ||
                Session.CurrentUser.Role != "Клиент")
            {
                MessageBox.Show("Эта функция доступна клиентам.");
                return;
            }

            NavigationService.Navigate(new AppointmentPage());
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
                NavigationService.GoBack();
            else
                NavigationService.Navigate(new HomePage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            NavigationService.Navigate(new HomePage());
        }
    }
}