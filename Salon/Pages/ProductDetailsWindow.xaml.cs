using CosmoLozha.Data;
using Salon;
using System.Linq;
using System.Windows;

namespace CosmoLozha.Pages
{
    public partial class ProductDetailsWindow : Window
    {
        private Products product;

        public ProductDetailsWindow(Products selectedProduct)
        {
            InitializeComponent();
            product = selectedProduct;
            NameText.Text = product.Name;
            DescriptionText.Text = product.Description;
            ManufacturerText.Text = "Производитель: " + product.Manufacturers.Name;
            TypeText.Text = "Тип: " + product.ProductTypes.Name;
            PriceText.Text = "Цена: " + (product.Price * (1 - product.Discount / 100m)).ToString("0.00") + " ₽";
            double rating = product.Reviews.Any() ? product.Reviews.Average(r => (double)r.Rating) : 0;
            RatingText.Text = rating == 0 ? "Оценок пока нет" : "Средняя оценка: " + rating.ToString("0.0") + " / 5";
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Войдите в аккаунт, чтобы добавить товар в корзину.");
                return;
            }
            Cart.Add(product);
            MessageBox.Show("Товар добавлен в корзину.");
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
