using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PCBuilder
{
    public partial class MainWindow : Window
    {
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

        }


        private void SortBoxManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }
        
        private void UpdateList()
        {
            if (!IsLoaded) return;
            var query = db.basepart_.AsQueryable();
            if (SortBoxManufacturer.SelectedValue is int m && m != 0)
                query = query.Where(x => x.manufacturerid == m);
            if (SortBoxType.SelectedValue is int t && t !=0)
                query = query.Where(x => x.parttypeid == t);
            PartList.ItemsSource = query.ToList();
        }

      
    }
}
