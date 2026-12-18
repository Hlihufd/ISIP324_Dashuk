using System.Windows;
using CosmoLozha.Pages;

namespace CosmoLozha
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainFrame.Navigate(new HomePage());
        }
    }
}