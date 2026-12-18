using System.Windows;
using System.Windows.Controls;
using CosmoLozha.Data;

namespace CosmoLozha.Pages
{
    public partial class HomePage : Page
    {
        public HomePage()
        {
            InitializeComponent();
            UpdatePage();
        }

        private void UpdatePage()
        {
            if (Session.CurrentUser != null)
            {
                WelcomeText.Text = "Здравствуйте, " +
                                   Session.CurrentUser.FullName;

                LoginButton.Visibility = Visibility.Collapsed;
                AccountButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Visible;
            }
            else
            {
                WelcomeText.Text = "";

                LoginButton.Visibility = Visibility.Visible;
                AccountButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Collapsed;
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void Account_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser != null)
            {
                NavigationService.Navigate(
                    new RolePage(Session.CurrentUser.Role));
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;
            UpdatePage();
        }
    }
}