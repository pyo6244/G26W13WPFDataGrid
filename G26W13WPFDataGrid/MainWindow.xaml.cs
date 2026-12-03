using System.Windows;

namespace G26W13WPFDataGrid;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new GundamViewModel();
    }
}