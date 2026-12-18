using CosmoLozha.Data;
using Salon;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class ManagerPage : Page
    {
        public ManagerPage()
        {
            InitializeComponent();

            if (Session.CurrentUser == null ||
                Session.CurrentUser.Role != "Менеджер")
            {
                MessageBox.Show("Доступ только для менеджера.");
                NavigationService.Navigate(new LoginPage());
                return;
            }

            LoadData();
        }

        private void LoadData()
        {
            AppointmentsGrid.ItemsSource =
                DB.Context.Appointments.Select(a => new
                {
                    a.AppointmentId,
                    Клиент = a.Users.FullName,
                    Мастер = a.Users1.FullName,
                    Услуга = a.Services.Name,
                    Дата = a.StartAt,
                    Статус = a.Status
                }).ToList();

            OrdersGrid.ItemsSource =
                DB.Context.Orders.Select(o => new
                {
                    o.OrderId,
                    Клиент = o.Users.FullName,
                    o.CreatedAt,
                    o.DeliveryDate,
                    o.TotalPrice,
                    o.Status
                }).ToList();

            ProductsGrid.ItemsSource =
                DB.Context.Products.Select(p => new
                {
                    p.ProductId,
                    p.Name,
                    p.Price,
                    p.Discount,
                    p.IsActive
                }).ToList();

            ManufacturersGrid.ItemsSource =
                DB.Context.Manufacturers.ToList();

            TypesGrid.ItemsSource =
                DB.Context.ProductTypes.ToList();

            ServicesGrid.ItemsSource =
                DB.Context.Services.ToList();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void CancelAppointment_Click(
            object sender, RoutedEventArgs e)
        {
            if (AppointmentsGrid.SelectedItem == null)
                return;

            dynamic row = AppointmentsGrid.SelectedItem;

            Appointments appointment =
                DB.Context.Appointments.Find((int)row.AppointmentId);

            if (appointment != null)
            {
                appointment.Status = "Отменена";
                DB.Context.SaveChanges();
                LoadData();
            }
        }

        private void CompleteOrder_Click(
            object sender, RoutedEventArgs e)
        {
            if (OrdersGrid.SelectedItem == null)
                return;

            dynamic row = OrdersGrid.SelectedItem;

            Orders order =
                DB.Context.Orders.Find((int)row.OrderId);

            if (order != null)
            {
                order.Status = "Выдан";
                DB.Context.SaveChanges();
                LoadData();
            }
        }

        private void ToggleProduct_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
                return;

            dynamic row = ProductsGrid.SelectedItem;

            Products product =
                DB.Context.Products.Find((int)row.ProductId);

            if (product != null)
            {
                product.IsActive = !product.IsActive;
                DB.Context.SaveChanges();
                LoadData();
            }
        }

        private void Discount_Click(
            object sender, RoutedEventArgs e)
        {
            if (ProductsGrid.SelectedItem == null)
            {
                MessageBox.Show("Сначала выберите товар.");
                return;
            }

            decimal discount;

            if (!decimal.TryParse(DiscountBox.Text, out discount) ||
                discount < 0 || discount > 100)
            {
                MessageBox.Show("Введите скидку от 0 до 100.");
                return;
            }

            dynamic row = ProductsGrid.SelectedItem;

            Products product =
                DB.Context.Products.Find((int)row.ProductId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден.");
                return;
            }

            product.Discount = discount;

            DB.Context.SaveChanges();

            DiscountBox.Clear();
            LoadData();

            MessageBox.Show("Скидка успешно изменена.");
        }

        private void AddManufacturer_Click(
            object sender, RoutedEventArgs e)
        {
            string name = ManufacturerBox.Text.Trim();

            if (name == "")
                return;

            DB.Context.Manufacturers.Add(
                new Manufacturers { Name = name });

            DB.Context.SaveChanges();

            ManufacturerBox.Clear();
            LoadData();
        }

        private void AddType_Click(
            object sender, RoutedEventArgs e)
        {
            string name = TypeBox.Text.Trim();

            if (name == "")
                return;

            DB.Context.ProductTypes.Add(
                new ProductTypes { Name = name });

            DB.Context.SaveChanges();

            TypeBox.Clear();
            LoadData();
        }

        private void AddService_Click(
            object sender, RoutedEventArgs e)
        {
            decimal price;

            if (ServiceBox.Text.Trim() == "" ||
                !decimal.TryParse(ServicePriceBox.Text, out price) ||
                price < 0)
            {
                MessageBox.Show(
                    "Введите название услуги и корректную цену.");
                return;
            }

            DB.Context.Services.Add(new Services
            {
                Name = ServiceBox.Text.Trim(),
                Price = price,
                Description = "",
                DurationMinutes = 60,
                IsActive = true
            });

            DB.Context.SaveChanges();

            ServiceBox.Clear();
            ServicePriceBox.Clear();

            LoadData();
        }

        private void Back_Click(
            object sender, RoutedEventArgs e)
        {
            if (NavigationService != null &&
                NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
            else
            {
                NavigationService.Navigate(new HomePage());
            }
        }
    }
}