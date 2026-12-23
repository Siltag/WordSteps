using WordSteps.ViewModels;

namespace WordSteps.Views;

public partial class QuizPage : ContentPage
{
    public QuizPage(QuizViewModel viewModel)
    {
        InitializeComponent();      // Build controls from the XAML.
        BindingContext = viewModel; // Tell bindings where to find values and commands.
    }
}
