using NoteTaker.Core;
using NoteTakerGui.ViewModels;

namespace NoteTakerGui
{
    public partial class MainWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(new ApiClient());
        }
    }
}
