using System.Windows.Input;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;
///<summary> Shows the details of the item and lets the user request a hire. 
/// item ID received via shell navigation query parameter, also checks if item owned by current 
/// user to either hide or show the request hire button. QueryProperty was AI suggested 
/// pattern to receive id from navigation and map to ItemId property to keep separation of conerns
/// by having pages communicate via route parameters instead of holding direct references.
/// </summary>
[QueryProperty(nameof(ItemId), "itemId")]
public class ItemDetailViewModel : BaseViewModel
{
    private readonly IItemRepository _itemRepository;
    private readonly IHireRepository _hireRepository;
    private readonly IAuthenticationService _authService;
    ///<summary> Id passed via navigation to load correct item to item detail page</summary>
    public int ItemId {get; set;}
    ///<summary> item details loaded from repo</summary>
    public Item? Item {get; set;}
    ///<summary> hides hire button if true user is owner</summary>
    public bool IsOwner {get; set;}
    ///<summary> shows hire button if true user isn't owner</summary>
    public bool IsNotOwner => !IsOwner;
    public DateTime StartDate {get; set;} = DateTime.Today.AddDays(1);
    ///<summary> Requested start date from tomorrow</summary>
    public DateTime EndDate {get; set;} = DateTime.Today.AddDays(2);
    ///<summary> requested enddate default shows 2 days from today</summary>
    ///<summary> command to reload item</summary>
    public ICommand LoadItemCommand {get;}
    ///<summary> command for hire button</summary>
    public ICommand RequestHireCommand {get;}

    public ItemDetailViewModel(
        IItemRepository itemRepository,
        IHireRepository hireRepository,
        IAuthenticationService authService)
    {
        _itemRepository = itemRepository;
        _hireRepository = hireRepository;
        _authService = authService;
        Title = "Item Details";
        LoadItemCommand = new Command(async () => await LoadItemAsync());
        RequestHireCommand = new Command(async () => await RequestHireAsync());
    }
    ///<summary> triggers the initial load and called when page appears</summary>
    public async Task InitialiseAsync()
    {
        await LoadItemAsync();
    }
    ///<summary> loads item by id from repo and uses RunWithBusyIndicator 
    /// the error handling from BaseViewModel to avoid repeating try/catch/finally DRY principle
    /// compares ownerid to loged in user to check if owner</summary>
    private async Task LoadItemAsync()
    {
        await RunWithBusyIndicator(async () =>
        {
            Item = await _itemRepository.GetByIdAsync(ItemId);
            if (Item != null)
            {
                IsOwner = Item.OwnerId == _authService.CurrentUser?.Id;
                OnPropertyChanged(nameof(Item));
                OnPropertyChanged(nameof(IsOwner));
                OnPropertyChanged(nameof(IsNotOwner));
            }
        });
    }
    ///<summary> submits the hire request to hire repo and checks end date is after startdate
    /// if successful navigates to main page otherwise shows error</summary>
    private async Task RequestHireAsync()
    {
        await RunWithBusyIndicator(async () =>
        {
            if (EndDate <= StartDate)
            {
                SetError("Start date cannot be before end date");
                return;
            }
            var success = await _hireRepository.CreateHireAsync(ItemId, StartDate, EndDate);
            if (success)
            {
                await Shell.Current.GoToAsync("..");
            }
            else
            {
                SetError("Sorry, something has gone wrong with your request.");
            }
        });
    }
}