using CosmoLozha.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class ClientAccountPage : Page
    {
        public ClientAccountPage()
        {
            InitializeComponent();
            if (Session.CurrentUser == null || Session.CurrentUser.Role != "Клиент")
            {
                MessageBox.Show("Страница доступна клиенту после входа.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            int id = Session.CurrentUser.UserId;
            var appointments = DB.Context.Appointments.Where(a => a.ClientId == id)
                .Select(a => new {
                    Услуга = a.Services.Name,
                    Мастер = a.Users1.FullName,
                    Дата = a.StartAt,
                    Цена = a.Price,
                    Статус = a.Status
                }).ToList();
            var orders = DB.Context.Orders.Where(o => o.ClientId == id)
                .Select(o => new {
                    Номер = o.OrderId,
                    Дата = o.CreatedAt,
                    Получение = o.DeliveryDate,
                    Сумма = o.TotalPrice,
                    Статус = o.Status
                }).ToList();

            AppointmentsGrid.ItemsSource = appointments;
            OrdersGrid.ItemsSource = orders;
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new HomePage());
        }
    }
}
