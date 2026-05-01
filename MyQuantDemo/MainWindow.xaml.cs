using MyQuantDemo.Controls;
using MyQuantDemo.ViewModels;

namespace MyQuantDemo
{
    public partial class MainWindow : MetroWindow
    {
        public MainWindow(MainWindowViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}