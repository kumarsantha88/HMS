using System.Collections.ObjectModel;
using System.Windows;
using WpfApplication = System.Windows.Application;
using Hms.Application.Abstractions;
using Hms.Domain.Entities;
using Prism.Commands;
using Prism.Mvvm;
namespace Hms.Desktop.ViewModels;

public sealed class LabViewModel : BindableBase
{
    private readonly ILabService _service; private int _patientId; private string _testCode = "CBC"; private string _testName = "Complete Blood Count";
    public ObservableCollection<LabOrder> Orders { get; } = new();
    public int PatientId { get => _patientId; set => SetProperty(ref _patientId, value); }
    public string TestCode { get => _testCode; set => SetProperty(ref _testCode, value); }
    public string TestName { get => _testName; set => SetProperty(ref _testName, value); }
    public DelegateCommand CreateCommand { get; }
    public LabViewModel(ILabService service) { _service = service; CreateCommand = new DelegateCommand(async () => await CreateAsync()); _ = LoadAsync(); }
    private async Task LoadAsync()
    {
        try
        {
            var rows = await _service.GetOrdersAsync();
            WpfApplication.Current.Dispatcher.Invoke(() =>
            {
                Orders.Clear();
                foreach (var x in rows)
                    Orders.Add(x);
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lab orders");
        }
    }
    private async Task CreateAsync()
    {
        try
        {
            await _service.CreateOrderAsync(new LabOrder { PatientId = PatientId, TestCode = TestCode, TestName = TestName, OrderNumber = $"LAB-{DateTime.UtcNow:yyyyMMddHHmmssfff}" });
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Create lab order");
        }
    }
}