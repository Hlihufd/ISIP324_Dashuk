// ЗАМЕНА существующего RolePage.xaml.cs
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
            TitleText.Text = "Личный кабинет: " + role;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new HomePage());
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            NavigationService.Navigate(new HomePage());
        }

        private void OpenCabinet_Click(object sender, RoutedEventArgs e)
        {
            if (role == "Клиент") NavigationService.Navigate(new ClientAccountPage());
            else if (role == "Мастер") NavigationService.Navigate(new MasterPage());
            else if (role == "Менеджер") NavigationService.Navigate(new ManagerPage());
            else if (role == "Администратор") NavigationService.Navigate(new AdminPage());
        }
    }
}
