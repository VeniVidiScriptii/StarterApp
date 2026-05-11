using System.Collections.ObjectModel;
using System.Windows.Input;
using StarterApp.Database.Enums;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

///<summary>
/// collects item details and validates then before passing them to item service for saving
/// </summary>

public class CreateItemViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly IAuthenticationService _authService;
    ///<summary> The items title </summary>
    public string ItemTitle {get; set;} = string.Empty;
    ///<summary> the items description</summary>
    public string Description {get; set;} = string.Empty;
    ///<summary> cost to hire item per day</summary>
    public decimal Dailyrate {get; set;}
    ///<summary> taking latitude for item location</summary>
    public double Latitude {get; set;}
    ///<summary> taking longiude for item lcoation</summary>
    public double Longitude {get; set;}
    ///<summary>User selectable category </summary>
    public ItemCategory SelectedCategory {get; set;}
    ///<summary> the categories availanle for picker</summary>
    public ObservableCollection<ItemCategory> Categories {get; } =
    new (Enum.GetValues<ItemCategory>());
    ///<summary>command to trigger item creation for submit button</summary>
    public ICommand CreateItemCommand {get;}

    public CreateItemViewModel(IItemService itemService, IAuthenticationService authService)
    {
        _itemService = itemService;
        _authService = authService;
        CreateItemCommand = new Command(async () => await CreateItemAsync());
    }
    ///<summary> checking fields aren't empty and price is greater than zero before save</summary>
    private bool IsValid() =>
    !string.IsNullOrWhiteSpace(ItemTitle) &&
    !string.IsNullOrWhiteSpace(Description) &&
    Dailyrate > 0;
    ///<summary> checks form is valid, creates Item via service layer.
    /// if not valid or error alerts the user otherwise user is navigated to main page on creation</summary>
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
                OwnerId = _authService.CurrentUser?.Id ?? 0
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