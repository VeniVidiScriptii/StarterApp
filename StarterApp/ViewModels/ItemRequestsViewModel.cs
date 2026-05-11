using System.Collections.ObjectModel;
using System.Windows.Input;
using StarterApp.Database.Data.Repositories;
namespace StarterApp.ViewModels;

public class ItemRequestsViewModel : BaseViewModel
{
    private readonly IHireRepository _hireRepository;
    public ObservableCollection<HireRecord> OutgoingHires {get;} = new();
    public ICommand LoadHiresCommand {get;}
    public ItemRequestsViewModel(IHireRepository hireRepository)
    {
        _hireRepository = hireRepository;
        Title = "Your requested items";
        LoadHiresCommand = new Command(async () => await LoadHiresAsync());
    }

    public async Task InitialiseAsync()
    {
        await LoadHiresAsync();
    }
    private async Task LoadHiresAsync()
    {
            await RunWithBusyIndicator(async () =>
            {
                var result = await _hireRepository.GetOutgoingAsync();
                OutgoingHires.Clear();
                foreach (var hire in result)
                {
                    OutgoingHires.Add(hire);
                }
            });
        }
    }
