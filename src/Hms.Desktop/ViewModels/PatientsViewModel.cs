using System.Collections.ObjectModel; using System.Windows; using WpfApplication = System.Windows.Application; using Hms.Application.Abstractions; using Hms.Domain.Entities; using Prism.Commands; using Prism.Mvvm;
namespace Hms.Desktop.ViewModels;
public sealed class PatientsViewModel : BindableBase
{
 private readonly IPatientService _service; private string _searchText="";
 public ObservableCollection<Patient> Patients { get; }=new();
 public Patient NewPatient { get; set; }=new() { DateOfBirth=DateOnly.FromDateTime(DateTime.Today), Gender="Unknown" };
 public string SearchText { get=>_searchText; set { SetProperty(ref _searchText,value); _=LoadAsync(); } }
 public DelegateCommand AddCommand { get; }
 public PatientsViewModel(IPatientService service) { _service=service; AddCommand=new DelegateCommand(async()=>await AddAsync()); _=LoadAsync(); }
 private async Task LoadAsync() { try { var items=await _service.SearchAsync(SearchText); WpfApplication.Current.Dispatcher.Invoke(()=>{Patients.Clear(); foreach(var p in items) Patients.Add(p);}); } catch(Exception ex) { WpfApplication.Current.Dispatcher.Invoke(()=>MessageBox.Show(ex.Message,"Patient search")); } }
 private async Task AddAsync() { try { await _service.CreateAsync(NewPatient); NewPatient=new Patient { DateOfBirth=DateOnly.FromDateTime(DateTime.Today),Gender="Unknown" }; RaisePropertyChanged(nameof(NewPatient)); await LoadAsync(); } catch(Exception ex) { MessageBox.Show(ex.Message,"Add patient"); } }
}