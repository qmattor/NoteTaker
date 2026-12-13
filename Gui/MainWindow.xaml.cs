using System.Windows;
using NoteTakerGui.ViewModels;

namespace NoteTakerGui
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}
