using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;

namespace PCBuilder
{
    public partial class MainWindow : Window
    {
        private const string Placeholder = "🔍Введите название...";
        private readonly PCBuilderDBEntities db = new PCBuilderDBEntities();
        public List<manufacturer_> Manufacturers { get; set; }
        public List<parttype_> PartTypes { get; set; }
        public int? SelectedManufacturerId { get; set; }
        public int? SelectedTypesID { get; set; }
        public MainWindow()
        {
            InitializeComponent();
            Manufacturers = db.manufacturer_.ToList();
            PartTypes = db.parttype_.ToList();
            Manufacturers.Insert(0, new manufacturer_());
            PartTypes.Insert(0, new parttype_());
            DataContext = this;
        }

        private void UserBuildsBtn_Click(object sender, RoutedEventArgs e)
        {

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

            var query = db.basepart_.AsQueryable();
            string text = SearchBox.Text.Trim();

            if (SortBoxManufacturer.SelectedValue is int m && m != 0)
                query = query.Where(x => x.manufacturerid == m);

            if (SortBoxType.SelectedValue is int t && t !=0)
                query = query.Where(x => x.parttypeid == t);

            if(!string.IsNullOrEmpty(text) && text != Placeholder)
                query = query.Where(p => p.name.Contains(text));
            PartList.ItemsSource = query.ToList();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateList();
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if(SearchBox.Text == Placeholder)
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

        }
    }
}
