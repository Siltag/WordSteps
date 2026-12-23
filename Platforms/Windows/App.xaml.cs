namespace WordSteps.WinUI;

// Windows starts here and passes control to our MAUI setup.
public partial class App : MauiWinUIApplication
{
    public App() => InitializeComponent();
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
