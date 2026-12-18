using CosmoLozha.Data;
using Salon;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class CheckoutWindow : Window
    {
        public CheckoutWindow()
        {
            InitializeComponent();
            DeliveryDateBox.SelectedDate = DateTime.Today.AddDays(1);
            DeliveryDateBox.DisplayDateStart = DateTime.Today;
            DeliveryDateBox.DisplayDateEnd = DateTime.Today.AddDays(7);
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null || Cart.Items.Count == 0 ||
                DeliveryDateBox.SelectedDate == null || PaymentBox.SelectedItem == null)
            {
                MessageBox.Show("Проверьте данные заказа.");
                return;
            }

            DateTime delivery = DeliveryDateBox.SelectedDate.Value.Date;
            if (delivery < DateTime.Today || delivery > DateTime.Today.AddDays(7))
            {
                MessageBox.Show("Дата получения должна быть в пределах семи дней.");
                return;
            }

            Orders order = new Orders
            {
                ClientId = Session.CurrentUser.UserId,
                CreatedAt = DateTime.Now,
                DeliveryDate = delivery,
                PaymentMethod = ((ComboBoxItem)PaymentBox.SelectedItem).Content.ToString(),
                Status = "В обработке",
                TotalPrice = Cart.Total()
            };

            DB.Context.Orders.Add(order);
            DB.Context.SaveChanges();

            foreach (CartItem item in Cart.Items)
            {
                DB.Context.OrderItems.Add(new OrderItems
                {
                    OrderId = order.OrderId,
                    ProductId = item.Product.ProductId,
                    Quantity = item.Quantity,
                    Price = item.FinalPrice
                });
            }

            DB.Context.SaveChanges();
            Cart.Items.Clear();
            MessageBox.Show("Заказ оформлен.");
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
