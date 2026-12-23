using Microsoft.Extensions.DependencyInjection;
namespace WordSteps;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        _services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        // Create pages only after App.xaml has loaded our shared styles.
        var shell = _services.GetRequiredService<AppShell>();
        return new Window(shell) { Title = "WordSteps", Width = 1060, Height = 760 };
    }
}
