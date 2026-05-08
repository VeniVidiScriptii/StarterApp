using StarterApp.ViewModels;
namespace StarterApp.Views;
public partial class CreateItemPage : ContentPage
{
    private readonly CreateItemViewModel _viewModel;
    public CreateItemPage(CreateItemViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }
}