using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PCBuilder
{
    public partial class MainWindow : Window
    {
        private const string Placeholder = "🔍Введите название...";
        private readonly PCBuilderEntities db = DB.Context;
        public List<manufacturer_> Manufacturers { get; set; }
        public List<parttype_> PartTypes { get; set; }
        public int? SelectedManufacturerId { get; set; }
        public int? SelectedTypesID { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Manufacturers = db.manufacturer_.ToList();
            PartTypes = db.parttype_.ToList();
            Manufacturers.Insert(0, new manufacturer_ { name = "Все" });
            PartTypes.Insert(0, new parttype_ { name = "Все" });
            DataContext = this;
            UpdateSelectedCount();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        public void UpdateSelectedCount()
        {
            SelectedСomponentsBtn.Content = $"Выбранные компоненты ({DB.SelectedParts.Count})";
        }

        private void CatalogBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Visibility = Visibility.Collapsed;
        }

        private void UserBuildsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new Pages.BuildsPage());
        }

        private void SelectedСomponentsBtn_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new Pages.ComponentsPage());

        }


        private void SortBoxManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void UpdateList()
        {
            if (!IsLoaded) return;

            MainFrame.Visibility = Visibility.Collapsed;

            var query = db.basepart_.AsQueryable();
            string text = SearchBox.Text.Trim();

            if (SortBoxManufacturer.SelectedValue is int m && m != 0)
                query = query.Where(x => x.manufacturerid == m);

            if (SortBoxType.SelectedValue is int t && t != 0)
                query = query.Where(x => x.parttypeid == t);

            if (!string.IsNullOrEmpty(text) && text != Placeholder)
                query = query.Where(p => p.name.Contains(text));
            PartList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchBox.Text == Placeholder)
            {
                SearchBox.Text = "";
                SearchBox.Foreground = (Brush)FindResource("TextColor");
            }
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(SearchBox.Text))
            {
                SearchBox.Text = Placeholder;
                SearchBox.Foreground = (Brush)FindResource("SecondaryTextColor");
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button).DataContext as basepart_;

            string error = Compatibility.Check(part, DB.SelectedParts);
            if (error != null)
            {
                MessageBox.Show(error + "\n\nУдалите несовместимую деталь из выбранных компонентов или выберите другую.",
                    "Не подходит", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // накопителей можно несколько, остальных комплектующих - только по одному
            if (part.parttypeid == DB.StorageTypeId)
            {
                if (DB.SelectedParts.Any(x => x.id == part.id))
                {
                    MessageBox.Show("Этот накопитель уже добавлен");
                    return;
                }
            }
            else
            {
                DB.SelectedParts.RemoveAll(x => x.parttypeid == part.parttypeid);
            }

            DB.SelectedParts.Add(part);
            UpdateSelectedCount();
        }
    }
}