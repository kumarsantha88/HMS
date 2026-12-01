using Hms.Application.Abstractions;
using Hms.Domain.Entities;
using Hms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Hms.Infrastructure.Services;
public sealed class PatientService(HmsDbContext db) : IPatientService
{
 public async Task<IReadOnlyList<Patient>> SearchAsync(string? search, CancellationToken cancellationToken = default)
 {
  var query = db.Patients.AsNoTracking();
  if (!string.IsNullOrWhiteSpace(search)) query = query.Where(p => p.MedicalRecordNumber.Contains(search) || p.FirstName.Contains(search) || p.LastName.Contains(search));
  return await query.OrderBy(p => p.LastName).ThenBy(p => p.FirstName).Take(500).ToListAsync(cancellationToken);
 }
 public async Task<Patient> CreateAsync(Patient patient, CancellationToken cancellationToken = default)
 {
  if (string.IsNullOrWhiteSpace(patient.MedicalRecordNumber) || string.IsNullOrWhiteSpace(patient.FirstName) || string.IsNullOrWhiteSpace(patient.LastName)) throw new ArgumentException("MRN, first name and last name are required.");
  db.Patients.Add(patient); await db.SaveChangesAsync(cancellationToken); return patient;
 }
}