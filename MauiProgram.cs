using Microsoft.Extensions.DependencyInjection;
using WordSteps.Services;
using WordSteps.ViewModels;
using WordSteps.Views;

namespace WordSteps;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Singleton means every page gets the SAME notebook.
        // MAUI reads the constructors and supplies each requested object.
        builder.Services.AddSingleton<StudyBook>();
        builder.Services.AddSingleton<DeckViewModel>();
        builder.Services.AddSingleton<QuizViewModel>();
        builder.Services.AddSingleton<ResultsViewModel>();
        builder.Services.AddSingleton<DeckPage>();
        builder.Services.AddSingleton<QuizPage>();
        builder.Services.AddSingleton<ResultsPage>();
        builder.Services.AddSingleton<AppShell>();
        return builder.Build();
    }
}
