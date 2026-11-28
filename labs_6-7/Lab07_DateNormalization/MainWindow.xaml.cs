using System.Windows;
using DateNormalization.ViewModels;
namespace DateNormalization;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
