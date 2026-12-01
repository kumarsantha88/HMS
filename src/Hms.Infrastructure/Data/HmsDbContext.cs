using Hms.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Hms.Infrastructure.Data;
public sealed class HmsDbContext(DbContextOptions<HmsDbContext> options) : DbContext(options)
{
 public DbSet<Patient> Patients => Set<Patient>();
 public DbSet<LabOrder> LabOrders => Set<LabOrder>();
 public DbSet<LabResult> LabResults => Set<LabResult>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  modelBuilder.Entity<Patient>().HasIndex(x => x.MedicalRecordNumber).IsUnique();
  modelBuilder.Entity<Patient>().Property(x => x.MedicalRecordNumber).HasMaxLength(30).IsRequired();
  modelBuilder.Entity<Patient>().Property(x => x.FirstName).HasMaxLength(100).IsRequired();
  modelBuilder.Entity<Patient>().Property(x => x.LastName).HasMaxLength(100).IsRequired();
  modelBuilder.Entity<LabOrder>().HasIndex(x => x.OrderNumber).IsUnique();
  modelBuilder.Entity<LabOrder>().HasOne(x => x.Patient).WithMany(x => x.LabOrders).HasForeignKey(x => x.PatientId);
  modelBuilder.Entity<LabResult>().HasOne(x => x.LabOrder).WithOne(x => x.Result).HasForeignKey<LabResult>(x => x.LabOrderId);
 }
}