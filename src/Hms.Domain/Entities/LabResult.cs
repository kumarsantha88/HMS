namespace Hms.Domain.Entities;
public sealed class LabResult
{
 public int Id { get; set; }
 public int LabOrderId { get; set; }
 public LabOrder? LabOrder { get; set; }
 public string Value { get; set; } = string.Empty;
 public string? Units { get; set; }
 public string? ReferenceRange { get; set; }
 public string? Flag { get; set; }
 public DateTime ResultedUtc { get; set; } = DateTime.UtcNow;
 public string Source { get; set; } = "Manual";
}