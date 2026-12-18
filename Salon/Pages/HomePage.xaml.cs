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
            bool loggedIn = Session.CurrentUser != null;

            if (loggedIn)
            {
                WelcomeText.Text =
                    "Здравствуйте, " + Session.CurrentUser.FullName;

                LoginButton.Visibility = Visibility.Collapsed;
                RegisterButton.Visibility = Visibility.Collapsed;

                AccountButton.Visibility = Visibility.Visible;
                LogoutButton.Visibility = Visibility.Visible;
            }
            else
            {
                WelcomeText.Text = "";

                LoginButton.Visibility = Visibility.Visible;
                RegisterButton.Visibility = Visibility.Visible;

                AccountButton.Visibility = Visibility.Collapsed;
                LogoutButton.Visibility = Visibility.Collapsed;
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductsPage());
        }

        private void Appointment_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            if (Session.CurrentUser.Role != "Клиент")
            {
                MessageBox.Show(
                    "Записываться на услуги может только клиент.");
                return;
            }

            NavigationService.Navigate(new AppointmentPage());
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