using Hms.Application.Abstractions;
namespace Hms.Infrastructure.Integration;
/// <summary>Minimal HL7 v2 pipe-delimited parser for an ORU-style OBX. Validate against your trading-partner profile before production.</summary>
public sealed class Hl7V2Parser : IHl7MessageParser
{
 public Hl7Observation ParseObservation(string message)
 {
  if (string.IsNullOrWhiteSpace(message)) throw new ArgumentException("HL7 message is empty.", nameof(message));
  var segments=message.Replace("\r\n","\r").Split('\r',StringSplitOptions.RemoveEmptyEntries);
  var msh=segments.FirstOrDefault(s=>s.StartsWith("MSH|",StringComparison.Ordinal)) ?? throw new FormatException("MSH segment is missing.");
  var obx=segments.FirstOrDefault(s=>s.StartsWith("OBX|",StringComparison.Ordinal)) ?? throw new FormatException("OBX segment is missing.");
  var m=msh.Split('|'); var o=obx.Split('|');
  string Get(string[] a,int i)=>i<a.Length?a[i]:string.Empty;
  var pid=segments.FirstOrDefault(s=>s.StartsWith("PID|",StringComparison.Ordinal))?.Split('|');
  var obr=segments.FirstOrDefault(s=>s.StartsWith("OBR|",StringComparison.Ordinal))?.Split('|');
  return new Hl7Observation(Get(m,8), pid is null?string.Empty:Get(pid,3), obr is null?string.Empty:Get(obr,3), Get(o,3), Get(o,5), Get(o,6), Get(o,7), Get(o,8));
 }
}