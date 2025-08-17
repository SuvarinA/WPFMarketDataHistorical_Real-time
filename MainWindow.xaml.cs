using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Test2;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private MarketDataViewModel _viewModel;
    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MarketDataViewModel();
        this.DataContext = _viewModel;

        // Start the simulated data updates
        Task.Run(async () => await _viewModel.SimulateUpdates());
    }

    // private void ClickButton_Click(object sender, RoutedEventArgs e)
    // {
    //     MessageBox.Show("Hello from WPF!", "Message", MessageBoxButton.OK, MessageBoxImage.Information);
    // }
}
