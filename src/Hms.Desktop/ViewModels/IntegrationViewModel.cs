using System.Windows;
using WpfApplication = System.Windows.Application;
using Hms.Application.Abstractions;
using Prism.Commands;
using Prism.Mvvm;

namespace Hms.Desktop.ViewModels;

public sealed class IntegrationViewModel : BindableBase
{
    private readonly IMedicalDeviceAdapter _device;
    private readonly IHl7MessageParser _parser;
    private string _status = "Disconnected";
    private string _hl7Message = "MSH|^~\\&|ANALYZER|LAB|HMS|HOSPITAL|202601011200||ORU^R01|MSG0001|P|2.5\rPID|1||MRN0001||DOE^JANE\rOBR|1|ORD0001|LAB0001|CBC\rOBX|1|NM|WBC^White Blood Cells||7.2|10^9/L|4.0-11.0|N|||F";
    private string _parsedOutput = "";

    public string Status { get => _status; set => SetProperty(ref _status, value); }
    public string Hl7Message { get => _hl7Message; set => SetProperty(ref _hl7Message, value); }
    public string ParsedOutput { get => _parsedOutput; set => SetProperty(ref _parsedOutput, value); }
    public DelegateCommand ConnectCommand { get; }
    public DelegateCommand DisconnectCommand { get; }
    public DelegateCommand ParseCommand { get; }

    public IntegrationViewModel(IMedicalDeviceAdapter device, IHl7MessageParser parser)
    {
        _device = device;
        _parser = parser;
        ConnectCommand = new DelegateCommand(async () =>
        {
            try { await _device.ConnectAsync(); Status = "Simulator connected"; }
            catch (Exception ex) { Status = ex.Message; }
        });
        DisconnectCommand = new DelegateCommand(async () =>
        {
            await _device.DisconnectAsync();
            Status = "Disconnected";
        });
        ParseCommand = new DelegateCommand(Parse);
        _device.ResultReceived += OnResultReceived;
    }

    private void Parse()
    {
        try
        {
            var result = _parser.ParseObservation(Hl7Message);
            ParsedOutput = $"Message: {result.MessageType}\nPatient: {result.PatientId}\nOrder: {result.OrderId}\nObservation: {result.ObservationCode}\nValue: {result.Value} {result.Units}\nReference: {result.ReferenceRange}\nFlag: {result.AbnormalFlag}";
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "HL7 parsing"); }
    }

    private void OnResultReceived(object? sender, DeviceResultEventArgs e)
    {
        WpfApplication.Current.Dispatcher.Invoke(() => { Hl7Message = e.RawMessage; Parse(); });
    }
}
