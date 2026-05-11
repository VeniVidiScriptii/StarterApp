using StarterApp.ViewModels;

namespace StarterApp.Views;
public partial class ItemRequestsPage : ContentPage
{
    private readonly ItemRequestsViewModel _viewModel;
    public ItemRequestsPage(ItemRequestsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (!_viewModel.IsBusy)
        {
            await _viewModel.InitialiseAsync();

        }
    }
}