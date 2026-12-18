using CosmoLozha.Data;
using System.Windows;
using System.Windows.Controls;

namespace CosmoLozha.Pages
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent();
            if (Session.CurrentUser == null)
            {
                MessageBox.Show("Корзина доступна после авторизации.");
                NavigationService.Navigate(new LoginPage());
                return;
            }
            RefreshCart();
        }

        private void RefreshCart()
        {
            CartGrid.ItemsSource = null;
            CartGrid.ItemsSource = Cart.Items;
            TotalText.Text = "Итого: " + Cart.Total().ToString("0.00") + " ₽";
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            CartItem item = (CartItem)((FrameworkElement)sender).DataContext;
            Cart.Items.Remove(item);
            RefreshCart();
        }

        private void Checkout_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста.");
                return;
            }
            CheckoutWindow window = new CheckoutWindow();
            window.ShowDialog();
            RefreshCart();
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack) NavigationService.GoBack();
            else NavigationService.Navigate(new ProductsPage());
        }
    }
}
