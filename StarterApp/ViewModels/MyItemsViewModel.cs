using System.Collections.ObjectModel;
using System.Windows.Input;
using StarterApp.Database.Data.Repositories;
using StarterApp.Services;
using StarterApp.Database.Models;

namespace StarterApp.ViewModels;
///<summary> Shows owners listed items and any hirerequests for those items. GetByOwnerAsync
/// was AI suggested as a filter for the client side as the api doesnt have a my items endpoint so
/// items are filtered by users ID locally. item and hire requests load together with a 
/// runwithbusyindicator call </summary>
public class MyItemsViewModel : BaseViewModel
{
    private readonly IItemRepository _itemRepository;
    private readonly IHireRepository _hireRepository;
    private readonly IAuthenticationService _authService;
    ///<summary> the items listed by current user</summary>
    public ObservableCollection<Item> MyItems {get;} = new();
    ///<summary>the hire requests from other users for owners items </summary>
    public ObservableCollection<HireRecord> IncomingHires {get;} = new();
    public ICommand LoadHiresCommand {get;}
    public ICommand EditItemCommand {get;}
    
    public MyItemsViewModel(IItemRepository itemRepository, IHireRepository hireRepository, IAuthenticationService authService)
    {
        _itemRepository = itemRepository;
        _hireRepository = hireRepository;
        _authService = authService;
        Title = "My Items";
        LoadHiresCommand = new Command(async () => await LoadHiresAsync());
        EditItemCommand = new Command<Item>(async (item) => await EditItemAsync(item));
    }
    ///<summary> Loads owned items by filtering with users id (GetOwnerByAsync) and hire requests
    /// with one busy indicator as related data so we can avoid 2 separate loading states and confirm
    /// to DRY principles </summary>
    public async Task InitialiseAsync()
    {
        await LoadHiresAsync();
    }

    private async Task EditItemAsync(Item item)
    {
        if (item == null) return;
        await Shell.Current.GoToAsync($"{nameof(Views.EditItemPage)}?itemId={item.Id}");
    }
    private async Task LoadHiresAsync()
    {
        await RunWithBusyIndicator(async () =>
        {
            var ownerId = _authService.CurrentUser?.Id ?? 0;
            var items = await _itemRepository.GetByOwnerAsync(ownerId);
            MyItems.Clear();
            foreach (var item in items)
            {
                MyItems.Add(item);
            }
            var hires = await _hireRepository.GetIncomingAsync();
            IncomingHires.Clear();
            foreach (var hire in hires)
            {
                IncomingHires.Add(hire);
            }
        });
    }
}