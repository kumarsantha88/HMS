namespace Hms.Application.Abstractions;
public interface IMedicalDeviceAdapter
{
 event EventHandler<DeviceResultEventArgs>? ResultReceived;
 Task ConnectAsync(CancellationToken cancellationToken = default);
 Task DisconnectAsync(CancellationToken cancellationToken = default);
 Task SendWorklistAsync(string payload, CancellationToken cancellationToken = default);
}
public sealed class DeviceResultEventArgs(string rawMessage) : EventArgs { public string RawMessage { get; } = rawMessage; }