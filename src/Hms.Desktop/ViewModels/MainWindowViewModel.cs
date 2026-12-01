namespace Hms.Desktop.ViewModels;

public sealed class MainWindowViewModel
{
    private readonly IRegionManager _regions;
    public DelegateCommand<string> NavigateCommand { get; }
    public MainWindowViewModel(IRegionManager regions)
    {
        _regions = regions;
        NavigateCommand = new DelegateCommand<string>(Navigate);
    }

    private void Navigate(string? view)
    {
        if (!string.IsNullOrWhiteSpace(view))
            _regions.RequestNavigate("MainRegion", view);
    }
}