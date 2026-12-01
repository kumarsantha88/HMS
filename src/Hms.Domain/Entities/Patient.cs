namespace Hms.Domain.Entities;
public sealed class Patient
{
 public int Id { get; set; }
 public string MedicalRecordNumber { get; set; } = string.Empty;
 public string FirstName { get; set; } = string.Empty;
 public string LastName { get; set; } = string.Empty;
 public DateOnly DateOfBirth { get; set; }
 public string Gender { get; set; } = string.Empty;
 public string? Phone { get; set; }
 public string? Email { get; set; }
 public string? Address { get; set; }
 public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
 public ICollection<LabOrder> LabOrders { get; set; } = new List<LabOrder>();
 public string DisplayName => $"{FirstName} {LastName}";
}