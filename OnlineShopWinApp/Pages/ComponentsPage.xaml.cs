using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PCBuilder.Pages
{
    public partial class ComponentsPage : Page
    {
        public ComponentsPage()
        {
            InitializeComponent();
            UpdateList();
        }

        private void UpdateList()
        {
            PartsList.ItemsSource = DB.SelectedParts.OrderBy(x => x.parttypeid).ToList();
            TotalText.Text = DB.SelectedParts.Sum(x => x.price).ToString("N0") + " руб";
            ((MainWindow)Application.Current.MainWindow).UpdateSelectedCount();
        }

        private void RemoveBtn_Click(object sender, RoutedEventArgs e)
        {
            var part = (sender as Button).DataContext as basepart_;
            DB.SelectedParts.Remove(part);
            UpdateList();
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            if (DB.SelectedParts.Count == 0)
            {
                MessageBox.Show("Сначала выберите комплектующие");
                return;
            }

            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(AuthorBox.Text))
            {
                MessageBox.Show("Введите название сборки и имя автора");
                return;
            }

            var assembly = new assembly_();
            assembly.name = NameBox.Text.Trim();
            assembly.author = AuthorBox.Text.Trim();

            foreach (var part in DB.SelectedParts)
                assembly.partassembly_.Add(new partassembly_ { partid = part.id });

            DB.Context.assembly_.Add(assembly);
            DB.Context.SaveChanges();

            MessageBox.Show("Сборка сохранена");
            DB.SelectedParts.Clear();
            NameBox.Text = "";
            AuthorBox.Text = "";
            UpdateList();
        }
    }
}