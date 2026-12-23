using WordSteps.ViewModels;

namespace WordSteps.Views;

public partial class DeckPage : ContentPage
{
    public DeckPage(DeckViewModel viewModel)
    {
        InitializeComponent();      // Build controls from the XAML.
        BindingContext = viewModel; // Tell bindings where to find values and commands.
    }
}
