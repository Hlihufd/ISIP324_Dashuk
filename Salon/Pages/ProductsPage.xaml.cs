using CosmoLozha.Data;
using Salon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CosmoLozha.Pages
{
    public partial class ProductsPage : Page
    {
        private List<ProductView> products =
            new List<ProductView>();

        public ProductsPage()
        {
            InitializeComponent();

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                List<Products> data = DB.Context.Products
                    .Where(p => p.IsActive)
                    .ToList();

                products = data.Select(p => new ProductView
                {
                    ProductId = p.ProductId,
                    Name = p.Name,
                    Category = p.ProductTypes.Name,
                    Manufacturer = p.Manufacturers.Name,
                    Price = p.Price,
                    Discount = p.Discount,
                    FinalPrice = p.Price * (1 - p.Discount / 100m),

                    RatingValue = p.Reviews.Any()
                        ? p.Reviews.Average(r => (double)r.Rating)
                        : 0,

                    Rating = p.Reviews.Any()
                        ? p.Reviews.Average(r => (double)r.Rating)
                            .ToString("0.0") + " / 5"
                        : "Нет отзывов"
                }).ToList();

                CategoryBox.ItemsSource = products
                    .Select(p => p.Category)
                    .Distinct()
                    .OrderBy(c => c)
                    .Prepend("Все категории")
                    .ToList();

                CategoryBox.SelectedIndex = 0;
                SortBox.SelectedIndex = 0;

                UpdateProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void UpdateProducts()
        {
            if (ProductsGrid == null)
                return;

            IEnumerable<ProductView> result = products;

            string search = SearchBox.Text.Trim().ToLower();

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = result.Where(p =>
                    p.Name.ToLower().Contains(search));
            }

            if (CategoryBox.SelectedItem != null &&
                CategoryBox.SelectedItem.ToString() != "Все категории")
            {
                string category = CategoryBox.SelectedItem.ToString();

                result = result.Where(p =>
                    p.Category == category);
            }

            if (SortBox.SelectedIndex == 1)
                result = result.OrderBy(p => p.FinalPrice);

            else if (SortBox.SelectedIndex == 2)
                result = result.OrderByDescending(p => p.FinalPrice);

            else if (SortBox.SelectedIndex == 3)
                result = result.OrderByDescending(p => p.RatingValue);

            else
                result = result.OrderBy(p => p.Name);

            ProductsGrid.ItemsSource = result.ToList();
        }

        private ProductView GetSelectedProduct()
        {
            ProductView selected =
                ProductsGrid.SelectedItem as ProductView;

            if (selected == null)
            {
                MessageBox.Show("Сначала выберите товар.");
                return null;
            }

            return selected;
        }

        private void OpenDetails()
        {
            ProductView selected = GetSelectedProduct();

            if (selected == null)
                return;

            Products product = DB.Context.Products
                .FirstOrDefault(p =>
                    p.ProductId == selected.ProductId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден.");
                return;
            }

            ProductDetailsWindow window =
                new ProductDetailsWindow(product);

            window.ShowDialog();
        }

        private void Details_Click(
            object sender, RoutedEventArgs e)
        {
            OpenDetails();
        }

        private void Product_DoubleClick(
            object sender, MouseButtonEventArgs e)
        {
            if (ProductsGrid.SelectedItem != null)
                OpenDetails();
        }

        private void AddToCart_Click(
            object sender, RoutedEventArgs e)
        {
            ProductView selected = GetSelectedProduct();

            if (selected == null)
                return;

            if (Session.CurrentUser == null)
            {
                MessageBox.Show(
                    "Для добавления товара в корзину войдите в аккаунт.");

                NavigationService.Navigate(new LoginPage());
                return;
            }

            Products product = DB.Context.Products
                .FirstOrDefault(p =>
                    p.ProductId == selected.ProductId &&
                    p.IsActive);

            if (product == null)
            {
                MessageBox.Show("Товар больше недоступен.");
                LoadProducts();
                return;
            }

            Cart.Add(product);

            MessageBox.Show("Товар добавлен в корзину.");
        }

        private void Cart_Click(
            object sender, RoutedEventArgs e)
        {
            if (Session.CurrentUser == null)
            {
                MessageBox.Show(
                    "Для просмотра корзины войдите в аккаунт.");

                NavigationService.Navigate(new LoginPage());
                return;
            }

            NavigationService.Navigate(new CartPage());
        }

        private void SearchBox_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void CategoryBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortBox_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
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

        private class ProductView
        {
            public int ProductId { get; set; }

            public string Name { get; set; }

            public string Category { get; set; }

            public string Manufacturer { get; set; }

            public decimal Price { get; set; }

            public decimal Discount { get; set; }

            public decimal FinalPrice { get; set; }

            public string Rating { get; set; }

            public double RatingValue { get; set; }
        }
    }
}