using Hms.Application.Abstractions;
namespace Hms.Infrastructure.Integration;
/// <summary>Development simulator only. Replace with validated ASTM/HL7-over-TCP/serial/vendor SDK adapter.</summary>
public sealed class SimulatorDeviceAdapter : IMedicalDeviceAdapter
{
 public event EventHandler<DeviceResultEventArgs>? ResultReceived;
 public bool IsConnected { get; private set; }
 public Task ConnectAsync(CancellationToken cancellationToken = default) { IsConnected=true; return Task.CompletedTask; }
 public Task DisconnectAsync(CancellationToken cancellationToken = default) { IsConnected=false; return Task.CompletedTask; }
 public Task SendWorklistAsync(string payload, CancellationToken cancellationToken = default)
 { if(!IsConnected) throw new InvalidOperationException("Device is not connected."); return Task.CompletedTask; }
 public void SimulateResult(string hl7) { if(!IsConnected) throw new InvalidOperationException("Device is not connected."); ResultReceived?.Invoke(this,new DeviceResultEventArgs(hl7)); }
}