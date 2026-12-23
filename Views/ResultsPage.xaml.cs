using WordSteps.ViewModels;

namespace WordSteps.Views;

public partial class ResultsPage : ContentPage
{
    public ResultsPage(ResultsViewModel viewModel)
    {
        InitializeComponent();      // Build controls from the XAML.
        BindingContext = viewModel; // Tell bindings where to find values and commands.
    }

    // A page lifecycle event. The ViewModel does the actual calculation.
    protected override void OnAppearing()
    {
        base.OnAppearing();
        ((ResultsViewModel)BindingContext).Refresh();
    }
}
