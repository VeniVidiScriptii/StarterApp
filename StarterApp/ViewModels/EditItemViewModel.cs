using System.Windows.Input;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.ViewModels;
///<summary>Lets the items owner edit item details by receiving itemid via shell nav query param
/// uses full property with setter that triggers LoadItemAsync when ID set by navigation, 
/// AI suggested this pattern as previously OnAppearing happened before ID available </summary>

[QueryProperty(nameof(ItemId), "itemId")]
public class EditItemViewModel : BaseViewModel
{
    private readonly IItemRepository _itemRepository;
    private int _itemId;
    ///<summary> when navigation sets ID setter triggers LoadItemAsync so the form is filled 
    /// before page appears and _= discards the task.</summary>
    public int ItemId
    {
        get => _itemId;
        set
        {
            _itemId = value;
            OnPropertyChanged();
            _ = LoadItemAsync();//suggested by AI
        }
    }
    public string ItemTitle {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public decimal DailyRate {get; set;} 

    public ICommand LoadItemCommand {get;}
    public ICommand SaveItemCommand {get;}
    public EditItemViewModel(IItemRepository itemRepository)
    {
        _itemRepository = itemRepository;
        Title = "edit item";
        LoadItemCommand = new Command(async () => await LoadItemAsync());
        SaveItemCommand = new Command(async () => await SaveItemAsync());
    }

    public async Task InitialiseAsync()
    {
        await LoadItemAsync();
    }
    ///<summary> prefills form by loading existing item details and uses my 
    /// RunWithBusyIndicator from BaseviewModel to avoid repetition</summary>
    private async Task LoadItemAsync()
    {
        await RunWithBusyIndicator(async () =>
        {
            var item = await _itemRepository.GetByIdAsync(ItemId);
            if (item != null)
            {
                ItemTitle = item.Title;
                Description = item.Description;
                DailyRate = item.Dailyrate;
                OnPropertyChanged(nameof(ItemTitle));
                OnPropertyChanged(nameof(Description));
                OnPropertyChanged(nameof(DailyRate));
            }
        });
    }

    private bool IsValid() =>
    !string.IsNullOrWhiteSpace(ItemTitle) &&
    !string.IsNullOrWhiteSpace(Description) &&
    DailyRate > 0;
    ///<summary> validates fields and calls UpdateAsync on rep, api enforces only owner
    /// being able to udate server-side</summary>
    private async Task SaveItemAsync()
    {
        if (!IsValid())
        {
            SetError("Please fill in all sections");
            return;
        }
        await RunWithBusyIndicator(async () =>
        {
            var success = await _itemRepository.UpdateAsync(ItemId, ItemTitle, Description, DailyRate);
            if (success)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                SetError("Sorry there was an issue updating item, please try again.");
            }
        });
    }
}