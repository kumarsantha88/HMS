using Hms.Application.Abstractions;
using Hms.Domain.Entities;
using Hms.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace Hms.Infrastructure.Services;
public sealed class LabService(HmsDbContext db) : ILabService
{
 public async Task<IReadOnlyList<LabOrder>> GetOrdersAsync(CancellationToken cancellationToken = default) => await db.LabOrders.Include(x=>x.Patient).Include(x=>x.Result).OrderByDescending(x=>x.OrderedUtc).Take(500).AsNoTracking().ToListAsync(cancellationToken);
 public async Task<LabOrder> CreateOrderAsync(LabOrder order, CancellationToken cancellationToken = default)
 { if (!await db.Patients.AnyAsync(p=>p.Id==order.PatientId,cancellationToken)) throw new InvalidOperationException("Patient does not exist."); db.LabOrders.Add(order); await db.SaveChangesAsync(cancellationToken); return order; }
 public async Task SaveResultAsync(LabResult result, CancellationToken cancellationToken = default)
 { var order=await db.LabOrders.SingleOrDefaultAsync(x=>x.Id==result.LabOrderId,cancellationToken) ?? throw new InvalidOperationException("Lab order not found."); order.Status="Completed"; db.LabResults.Add(result); await db.SaveChangesAsync(cancellationToken); }
}