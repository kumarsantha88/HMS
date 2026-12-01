using Hms.Domain.Entities;
namespace Hms.Application.Abstractions;
public interface IPatientService
{
 Task<IReadOnlyList<Patient>> SearchAsync(string? search, CancellationToken cancellationToken = default);
 Task<Patient> CreateAsync(Patient patient, CancellationToken cancellationToken = default);
}