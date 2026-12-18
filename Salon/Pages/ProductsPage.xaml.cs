using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class ProductsPage : Page
    {
        private List<ProductView> products = new List<ProductView>();

        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var data = DB.Context.Products
                    .Where(p => p.IsActive)
                    .ToList();

                products = data.Select(p => new ProductView
                {
                    Name = p.Name,
                    Category = p.ProductTypes.Name,
                    Manufacturer = p.Manufacturers.Name,
                    Price = p.Price.ToString("0.00") + " ₽",
                    Discount = p.Discount.ToString(),
                    Rating = p.Reviews.Any()
                        ? p.Reviews.Average(r => (double)r.Rating).ToString("0.0") + " / 5"
                        : "Нет отзывов",
                    RatingValue = p.Reviews.Any()
                        ? p.Reviews.Average(r => (double)r.Rating)
                        : 0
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
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message);
            }
        }

        private void UpdateProducts()
        {
            if (products == null)
                return;

            var result = products.AsEnumerable();
            string search = SearchBox.Text.ToLower();

            if (!string.IsNullOrWhiteSpace(search))
                result = result.Where(p => p.Name.ToLower().Contains(search));

            if (CategoryBox.SelectedItem != null &&
                CategoryBox.SelectedItem.ToString() != "Все категории")
            {
                string category = CategoryBox.SelectedItem.ToString();
                result = result.Where(p => p.Category == category);
            }

            if (SortBox.SelectedIndex == 1)
                result = result.OrderBy(p => decimal.Parse(p.Price.Replace(" ₽", "")));
            else if (SortBox.SelectedIndex == 2)
                result = result.OrderByDescending(p => decimal.Parse(p.Price.Replace(" ₽", "")));
            else if (SortBox.SelectedIndex == 3)
                result = result.OrderByDescending(p => p.RatingValue);
            else
                result = result.OrderBy(p => p.Name);

            ProductsGrid.ItemsSource = result.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void CategoryBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private class ProductView
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public string Manufacturer { get; set; }
            public string Price { get; set; }
            public string Discount { get; set; }
            public string Rating { get; set; }
            public double RatingValue { get; set; }
        }
    }
}
