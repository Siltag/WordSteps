using Microsoft.Maui.ApplicationModel.DataTransfer;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WordSteps.Services;

namespace WordSteps.ViewModels;

public partial class ResultsViewModel : ObservableObject
{
    public StudyBook Book { get; }
    [ObservableProperty] private string _summary = "";
    [ObservableProperty] private string _message = "";

    public ResultsViewModel(StudyBook book) => Book = book;

    // The page calls this whenever the user opens the Results tab.
    public void Refresh()
    {
        Message = "";
        if (Book.Attempts.Count == 0)
        {
            Summary = "No completed rounds yet.";
            return; // Max cannot take the largest score of an empty list.
        }

        double best = Book.Attempts.Max(a => a.Percentage);
        Summary = $"Rounds: {Book.Attempts.Count}     Best: {best:F0}%";
    }

    // The toolkit drops Async from the generated name: CopyCommand.
    [RelayCommand]
    private async Task CopyAsync()
    {
        if (Book.Attempts.Count == 0)
        {
            Message = "Finish a quiz before copying a result.";
            return;
        }

        try
        {
            var latest = Book.Attempts[0];
            // Await allows the window to respond while the clipboard is busy.
            await Clipboard.Default.SetTextAsync($"{latest.Score} | {latest.Review}");
            Message = "Latest result copied. Paste it into your notes.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Message = "Clipboard unavailable. Please try again.";
        }
    }
}
