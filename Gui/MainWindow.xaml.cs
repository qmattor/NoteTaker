using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using NoteTaker.Core;
using NoteTakerGui.ViewModels;

namespace NoteTakerGui
{
    public partial class MainWindow
    {
        // Single-user for now; the same id will come from real auth later.
        private static readonly Guid LocalUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel(new NoteService(new InMemoryNoteStore(), LocalUserId));
        }

        // Right-click should select the row under the pointer before the menu opens.
        private void Tree_PreviewMouseRightButtonDown(object sender, MouseButtonEventArgs e)
        {
            DependencyObject? d = e.OriginalSource as DependencyObject;
            while (d != null && d is not TreeViewItem)
            {
                d = d is Visual || d is System.Windows.Media.Media3D.Visual3D
                    ? VisualTreeHelper.GetParent(d)
                    : LogicalTreeHelper.GetParent(d);
            }
            if (d is TreeViewItem item) item.IsSelected = true;
        }
    }
}
