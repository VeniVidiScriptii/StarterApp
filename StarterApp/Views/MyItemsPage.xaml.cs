using StarterApp.ViewModels;

namespace StarterApp.Views;
public partial class MyItemsPage : ContentPage
{
    private readonly MyItemsViewModel _viewModel;
    public MyItemsPage(MyItemsViewModel viewModel)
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