using System.Windows;
using Hms.Application.Abstractions;
using Hms.Desktop.Views;
using Hms.Infrastructure.Data;
using Hms.Infrastructure.Integration;
using Hms.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Prism.DryIoc;
using Prism.Ioc;
namespace Hms.Desktop;
public partial class App : PrismApplication
{
 protected override Window CreateShell() => Container.Resolve<MainWindow>();
 protected override void RegisterTypes(IContainerRegistry containerRegistry)
 {
  var config=new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json",optional:false,reloadOnChange:true).Build();
  var connection=config.GetConnectionString("Hms") ?? throw new InvalidOperationException("Missing ConnectionStrings:Hms.");
  containerRegistry.RegisterInstance<IConfiguration>(config);
  containerRegistry.RegisterInstance(new DbContextOptionsBuilder<HmsDbContext>().UseSqlServer(connection).Options);
  containerRegistry.Register<HmsDbContext>();
  containerRegistry.Register<IPatientService,PatientService>();
  containerRegistry.Register<ILabService,LabService>();
  containerRegistry.RegisterSingleton<IHl7MessageParser,Hl7V2Parser>();
  containerRegistry.RegisterSingleton<IMedicalDeviceAdapter,SimulatorDeviceAdapter>();
  containerRegistry.RegisterForNavigation<PatientsView>();
  containerRegistry.RegisterForNavigation<LabView>();
  containerRegistry.RegisterForNavigation<IntegrationView>();
 }
}