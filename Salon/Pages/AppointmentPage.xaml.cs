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
        private class AppointmentInfo
        {
            public DateTime StartAt { get; set; }
            public int DurationMinutes { get; set; }
        }

        public AppointmentPage()
        {
            InitializeComponent();

            MasterBox.SelectionChanged += MasterBox_SelectionChanged;

            ServiceBox.ItemsSource = DB.Context.Services
                .Where(s => s.IsActive)
                .ToList();

            DateBox.SelectedDate = DateTime.Today;

            LoadMasters();
            LoadTimes();
        }

        private void LoadMasters()
        {
            MasterBox.ItemsSource = null;

            List<Users> masters;

            if (ServiceBox.SelectedItem is Services)
            {
                Services service = (Services)ServiceBox.SelectedItem;

                masters = service.Users
                    .Where(u => u.IsActive && u.Role == "Мастер")
                    .ToList();
            }
            else
            {
                masters = DB.Context.Users
                    .Where(u => u.Role == "Мастер" && u.IsActive)
                    .ToList();
            }

            MasterBox.ItemsSource = masters;

            if (masters.Count > 0)
                MasterBox.SelectedIndex = 0;
            else
                TimeBox.ItemsSource = null;
        }

        private void ServiceBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            LoadMasters();
            LoadTimes();
        }

        private void MasterBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            LoadTimes();
        }

        private void DateBox_SelectedDateChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            LoadTimes();
        }

        // Получение записей мастера за выбранный день.
        private List<AppointmentInfo> GetAppointmentsForDay(
            int masterId,
            DateTime date)
        {
            DateTime startOfDay = date.Date;

            // AddDays выполняется до LINQ-запроса.
            DateTime nextDay = startOfDay.AddDays(1);

            var appointments = DB.Context.Appointments
                .Where(a =>
                    a.MasterId == masterId &&
                    a.StartAt >= startOfDay &&
                    a.StartAt < nextDay &&
                    a.Status != "Отменена")
                .Select(a => new
                {
                    a.StartAt,
                    a.ServiceId
                })
                .ToList();

            List<AppointmentInfo> result =
                new List<AppointmentInfo>();

            if (appointments.Count == 0)
                return result;

            List<int> serviceIds = appointments
                .Select(a => a.ServiceId)
                .Distinct()
                .ToList();

            var durations = DB.Context.Services
                .Where(s => serviceIds.Contains(s.ServiceId))
                .ToList()
                .ToDictionary(
                    s => s.ServiceId,
                    s => s.DurationMinutes);

            foreach (var appointment in appointments)
            {
                int duration;

                if (!durations.TryGetValue(
                    appointment.ServiceId,
                    out duration))
                {
                    duration = 30;
                }

                result.Add(new AppointmentInfo
                {
                    StartAt = appointment.StartAt,
                    DurationMinutes = duration
                });
            }

            return result;
        }

        // Проверка пересечения записей.
        private bool IsTimeAvailable(
            List<AppointmentInfo> appointments,
            DateTime slot,
            int durationMinutes)
        {
            DateTime slotEnd = slot.AddMinutes(durationMinutes);

            return !appointments.Any(a =>
                a.StartAt < slotEnd &&
                a.StartAt.AddMinutes(a.DurationMinutes) > slot);
        }

        private void LoadTimes()
        {
            TimeBox.ItemsSource = null;

            if (!(MasterBox.SelectedItem is Users) ||
                !(ServiceBox.SelectedItem is Services) ||
                !DateBox.SelectedDate.HasValue)
            {
                return;
            }

            Users master = (Users)MasterBox.SelectedItem;
            Services service = (Services)ServiceBox.SelectedItem;

            DateTime date = DateBox.SelectedDate.Value.Date;

            if (date < DateTime.Today)
                return;

            List<AppointmentInfo> appointments =
                GetAppointmentsForDay(master.UserId, date);

            List<string> times = new List<string>();

            // Рабочее время с 09:00 до 19:00.
            // Интервал между вариантами — 30 минут.
            for (int minutes = 9 * 60;
                 minutes < 19 * 60;
                 minutes += 30)
            {
                DateTime slot = date.AddMinutes(minutes);

                DateTime slotEnd =
                    slot.AddMinutes(service.DurationMinutes);

                if (slotEnd > date.AddHours(19))
                    continue;

                if (slot <= DateTime.Now)
                    continue;

                if (IsTimeAvailable(
                    appointments,
                    slot,
                    service.DurationMinutes))
                {
                    times.Add(slot.ToString("HH:mm"));
                }
            }

            TimeBox.ItemsSource = times;

            if (times.Count > 0)
                TimeBox.SelectedIndex = 0;
        }

        private void Book_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Сначала войдите в аккаунт.");

                NavigationService.Navigate(new LoginPage());
                return;
            }

            if (!(ServiceBox.SelectedItem is Services) ||
                !(MasterBox.SelectedItem is Users) ||
                !DateBox.SelectedDate.HasValue ||
                TimeBox.SelectedItem == null ||
                PaymentBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите услугу, мастера, дату, время и способ оплаты.");

                return;
            }

            Services service = (Services)ServiceBox.SelectedItem;
            Users master = (Users)MasterBox.SelectedItem;

            DateTime start = DateBox.SelectedDate.Value.Date
                .Add(TimeSpan.Parse(TimeBox.SelectedItem.ToString()));

            // Проверяем доступность времени повторно.
            List<AppointmentInfo> appointments =
                GetAppointmentsForDay(master.UserId, start.Date);

            if (!IsTimeAvailable(
                appointments,
                start,
                service.DurationMinutes))
            {
                MessageBox.Show(
                    "Это время уже занято. Выберите другое.");

                LoadTimes();
                return;
            }

            // Подтверждение с указанием стоимости.
            string confirmation =
                "Услуга: " + service.Name +
                "\nСтоимость: " + service.Price.ToString("N0") + " ₽" +
                "\nМастер: " + master.FullName +
                "\nДата: " + start.ToString("dd.MM.yyyy HH:mm") +
                "\nСпособ оплаты: " +
                ((ComboBoxItem)PaymentBox.SelectedItem).Content.ToString() +
                "\n\nПодтвердить запись?";

            if (MessageBox.Show(
                confirmation,
                "Подтверждение записи",
                MessageBoxButton.YesNo) != MessageBoxResult.Yes)
            {
                return;
            }

            Appointments appointment = new Appointments
            {
                ClientId = Session.CurrentUser.UserId,
                MasterId = master.UserId,
                ServiceId = service.ServiceId,
                StartAt = start,
                Price = service.Price,
                PaymentMethod =
                    ((ComboBoxItem)PaymentBox.SelectedItem)
                    .Content.ToString(),
                Comment = CommentBox.Text,
                Status = "Новая",
                CreatedAt = DateTime.Now
            };

            DB.Context.Appointments.Add(appointment);
            DB.Context.SaveChanges();

            MessageBox.Show("Вы успешно записаны!");

            NavigationService.Navigate(new ClientAccountPage());
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else if (NavigationService != null)
            {
                NavigationService.Navigate(new HomePage());
            }
        }
    }
}