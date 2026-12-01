namespace Hms.Domain.Entities;
public sealed class LabOrder
{
 public int Id { get; set; }
 public string OrderNumber { get; set; } = string.Empty;
 public int PatientId { get; set; }
 public Patient? Patient { get; set; }
 public string TestCode { get; set; } = string.Empty;
 public string TestName { get; set; } = string.Empty;
 public DateTime OrderedUtc { get; set; } = DateTime.UtcNow;
 public string Status { get; set; } = "Ordered";
 public LabResult? Result { get; set; }
}