using System.Windows;
using Hms.Desktop.ViewModels;
namespace Hms.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow(IRegionManager regionManager)
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(regionManager);
        regionManager.RegisterViewWithRegion("MainRegion", typeof(PatientsView));
    }
}