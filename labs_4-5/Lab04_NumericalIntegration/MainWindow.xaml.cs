using System.Windows;
using NumericalIntegration.ViewModels;
namespace NumericalIntegration;
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
