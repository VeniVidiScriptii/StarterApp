using System.Collections.ObjectModel;
using System.Windows.Input;
using StarterApp.Database.Enums;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public class CreateItemViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    public string ItemTitle {get; set;} = string.Empty;
    public string Description {get; set;} = string.Empty;
    public decimal Dailyrate {get; set;}
    public double Latitude {get; set;}
    public double Longitude {get; set;}
    public ItemCategory SelectedCategory {get; set;}

    public ObservableCollection<ItemCategory> Categories {get; } =
    new (Enum.GetValues<ItemCategory>());

    public ICommand CreateItemCommand {get;}

    public CreateItemViewModel(IItemService itemService)
    {
        _itemService = itemService;
        CreateItemCommand = new Command(async () => await CreateItemAsync());
    }

    private bool IsValid() =>
    !string.IsNullOrWhiteSpace(ItemTitle) &&
    !string.IsNullOrWhiteSpace(Description) &&
    Dailyrate > 0;
    private async Task CreateItemAsync()
    {
        try
        {
            if (!IsValid())
            {
                SetError("Please ensure all required fields are filled in");
                return;
            }
            var item = new Item
            {
                Title = ItemTitle,
                Description = Description,
                Dailyrate = Dailyrate,
                Latitude = Latitude,
                Longitude = Longitude,
                Category = SelectedCategory,
                OwnerId = 1 //comeback here
            };
            await _itemService.CreateItemAsync(item);
            //await Application.Current.MainPage.DisplayAlert("Item has been successfully listed");
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            SetError($"Sorry, something has gone wrong: {ex.Message}");
        }
    }
}