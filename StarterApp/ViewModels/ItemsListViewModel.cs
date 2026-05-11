using System.Collections.ObjectModel;
using System.Windows.Input;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;
///<Summary>
/// shows availabe items which are loaded from service area and 
/// handles navigation when user taps item to item detail page
/// </Summary>
public class ItemsListViewModel : BaseViewModel
{
    private readonly IItemService _itemService;

    public ObservableCollection<Item> Items {get;} = new();
    ///<summary> user tapping item triggers select item command and 
    /// loaditemscommand reloads item list
    /// </summary>
    public ICommand LoadItemsCommand {get;}
    public ICommand SelectItemCommand {get;}
    public ItemsListViewModel(IItemService itemService)
    {
        _itemService = itemService;
        Title = "Items available for hire";
        LoadItemsCommand = new Command(async () => await LoadItemsAsync());
        SelectItemCommand = new Command<Item>(async (item) => await SelectItemAsync(item));
    }
    ///<Summary> the initial page load</Summary>
    public async Task InitialiseAsync()
    {
        await LoadItemsAsync();
    }
    ///<Summary> gets items by service layer and populates list</Summary>
    private async Task LoadItemsAsync()
    {
        await RunWithBusyIndicator(async () =>
        {
            var result = await _itemService.GetAllItemsAsync();
            Items.Clear();
            foreach (var item in result)
            {
                Items.Add(item);
            }
        });
    }
    ///<Summary> navigates to item detail page, item ID is passed as a query to 
    /// detail page to load item details</Summary>
    private async Task SelectItemAsync(Item item)
    {
        if (item == null) return;
        await Shell.Current.GoToAsync($"{nameof(Views.ItemDetailPage)}?itemId={item.Id}");
    }
}