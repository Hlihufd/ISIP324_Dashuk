using CosmoLozha.Data;
using Salon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class AppointmentPage : Page
    {
        public AppointmentPage()
        {
            InitializeComponent();
            ServiceBox.ItemsSource = DB.Context.Services.Where(s => s.IsActive).ToList();
            DateBox.SelectedDate = DateTime.Today;
            LoadMasters();
            LoadTimes();
        }

        private void LoadMasters()
        {
            if (ServiceBox.SelectedItem is Services)
            {
                Services service = (Services)ServiceBox.SelectedItem;
                MasterBox.ItemsSource = service.Users.Where(u => u.IsActive).ToList();
            }
            else
                MasterBox.ItemsSource = DB.Context.Users.Where(u => u.Role == "Мастер" && u.IsActive).ToList();
        }

        private void ServiceBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadMasters();
            LoadTimes();
        }

        private void DateBox_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            LoadTimes();
        }

        private void LoadTimes()
        {
            TimeBox.ItemsSource = null;
            if (!(MasterBox.SelectedItem is Users) || !(DateBox.SelectedDate.HasValue))
                return;

            Users master = (Users)MasterBox.SelectedItem;
            DateTime date = DateBox.SelectedDate.Value.Date;
            List<string> times = new List<string>();

            for (int hour = 9; hour < 19; hour++)
            {
                DateTime slot = date.AddHours(hour);
                bool busy = DB.Context.Appointments.Any(a => a.MasterId == master.UserId &&
                    a.StartAt == slot && a.Status != "Отменена");
                if (!busy && slot > DateTime.Now)
                    times.Add(slot.ToString("HH:mm"));
            }
            TimeBox.ItemsSource = times;
            if (times.Count > 0) TimeBox.SelectedIndex = 0;
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            if (!(ServiceBox.SelectedItem is Services) || !(MasterBox.SelectedItem is Users) ||
                DateBox.SelectedDate == null || TimeBox.SelectedItem == null || PaymentBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите услугу, мастера, дату, время и оплату.");
                return;
            }

            Services service = (Services)ServiceBox.SelectedItem;
            Users master = (Users)MasterBox.SelectedItem;
            DateTime start = DateBox.SelectedDate.Value.Date.Add(TimeSpan.Parse(TimeBox.SelectedItem.ToString()));

            if (MessageBox.Show("Подтвердить запись на " + service.Name + " к мастеру " +
                master.FullName + " на " + start.ToString("dd.MM.yyyy HH:mm") + "?",
                "Подтверждение", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
                return;

            Appointments appointment = new Appointments
            {
                ClientId = Session.CurrentUser.UserId,
                MasterId = master.UserId,
                ServiceId = service.ServiceId,
                StartAt = start,
                Price = service.Price,
                PaymentMethod = ((ComboBoxItem)PaymentBox.SelectedItem).Content.ToString(),
                Comment = CommentBox.Text,
                Status = "Новая",
                CreatedAt = DateTime.Now
            };

            DB.Context.Appointments.Add(appointment);
            DB.Context.SaveChanges();
            MessageBox.Show("Вы записаны.");
            NavigationService.Navigate(new ClientAccountPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new HomePage());
        }
    }
}
