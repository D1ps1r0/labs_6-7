using System.Windows;
using DeanNotifications.ViewModels;
namespace DeanNotifications;
public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); DataContext = new MainViewModel(); }
}
