using System.Linq;
using System.Windows.Controls;

namespace PCBuilder.Pages
{
    public partial class BuildsPage : Page
    {
        public BuildsPage()
        {
            InitializeComponent();
            BuildsList.ItemsSource = DB.Context.assembly_.ToList();
        }

        private void BuildsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var build = BuildsList.SelectedItem as assembly_;
            if (build == null) return;

            TitleText.Text = build.name;
            AuthorText.Text = "Автор: " + build.author;
            TotalText.Text = "Цена сборки: " + build.TotalPriceText;
            PartsList.ItemsSource = build.partassembly_.Select(x => x.basepart_).OrderBy(x => x.parttypeid).ToList();
        }
    }
}