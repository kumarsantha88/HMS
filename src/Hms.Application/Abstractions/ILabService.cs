using Hms.Domain.Entities;
namespace Hms.Application.Abstractions;
public interface ILabService
{
 Task<IReadOnlyList<LabOrder>> GetOrdersAsync(CancellationToken cancellationToken = default);
 Task<LabOrder> CreateOrderAsync(LabOrder order, CancellationToken cancellationToken = default);
 Task SaveResultAsync(LabResult result, CancellationToken cancellationToken = default);
}