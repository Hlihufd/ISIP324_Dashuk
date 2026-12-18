using CosmoLozha.Data;
using Salon;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CosmoLozha.Pages
{
    public partial class MasterPage : Page
    {
        public MasterPage()
        {
            InitializeComponent();
            if (Session.CurrentUser == null || Session.CurrentUser.Role != "Мастер")
            {
                MessageBox.Show("Доступ только для мастера.");
                NavigationService.Navigate(new LoginPage());
                return;
            }
            LoadData();
        }

        private void LoadData()
        {
            int id = Session.CurrentUser.UserId;
            AppointmentsGrid.ItemsSource = DB.Context.Appointments.Where(a => a.MasterId == id)
                .Select(a => new {
                    a.AppointmentId,
                    Клиент = a.Users.FullName,
                    Телефон = a.Users.Phone,
                    Услуга = a.Services.Name,
                    Дата = a.StartAt,
                    Статус = a.Status
                }).ToList();

            var all = DB.Context.Services.Where(s => s.IsActive).ToList();
            var selected = Session.CurrentUser.Services.Select(s => s.ServiceId).ToList();
            ServicesList.ItemsSource = all;
            foreach (var item in all)
                if (selected.Contains(item.ServiceId))
                    ServicesList.SelectedItems.Add(item);
        }

        private void SaveServices_Click(object sender, RoutedEventArgs e)
        {
            Session.CurrentUser.Services.Clear();
            foreach (Services service in ServicesList.SelectedItems)
                Session.CurrentUser.Services.Add(service);
            DB.Context.SaveChanges();
            MessageBox.Show("Список услуг сохранён.");
        }

        private void AppointmentsGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null) return;
            dynamic row = AppointmentsGrid.SelectedItem;
            int id = row.AppointmentId;
            Appointments appointment = DB.Context.Appointments.Find(id);
            if (appointment == null) return;

            string info = "Клиент: " + appointment.Users.FullName + "\nТелефон: " +
                appointment.Users.Phone + "\nУслуга: " + appointment.Services.Name +
                "\nДата: " + appointment.StartAt.ToString("dd.MM.yyyy HH:mm");
            if (MessageBox.Show(info + "\n\nЗавершить запись?", "Запись",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                appointment.Status = "Выполнена";
                DB.Context.SaveChanges();
                LoadData();
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new HomePage());
        }
    }
}
