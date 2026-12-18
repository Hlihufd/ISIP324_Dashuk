using System.Windows;
using System.Windows.Controls;
using CosmoLozha.Data;

namespace CosmoLozha.Pages
{
    public partial class RolePage : Page
    {
        public RolePage(string role)
        {
            InitializeComponent();

            UserNameText.Text = Session.CurrentUser.FullName;

            switch (role)
            {
                case "Клиент":
                    RoleTitle.Text = "Личный кабинет клиента";
                    InfoText.Text =
                        "Здесь будут находиться ваши записи на услуги " +
                        "и история заказов косметики.";
                    break;

                case "Мастер":
                    RoleTitle.Text = "Кабинет мастера";
                    InfoText.Text =
                        "Здесь будут находиться ваши записи " +
                        "и список оказываемых услуг.";
                    break;

                case "Менеджер":
                    RoleTitle.Text = "Панель менеджера";
                    InfoText.Text =
                        "Здесь будет управление записями, заказами, " +
                        "товарами, производителями и услугами.";
                    break;

                case "Администратор":
                    RoleTitle.Text = "Панель администратора";
                    InfoText.Text =
                        "Здесь будет управление пользователями " +
                        "и их ролями.";
                    break;
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser = null;

            NavigationService.Navigate(new HomePage());
        }
    }
}