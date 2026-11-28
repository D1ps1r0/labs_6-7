using System.Windows;
using StudentRegistry.ViewModels;
namespace StudentRegistry;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
