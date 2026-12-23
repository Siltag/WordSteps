using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WordSteps.Models;
using WordSteps.Services;

namespace WordSteps.ViewModels;

public partial class DeckViewModel : ObservableObject
{
    public StudyBook Book { get; }

    // Each field below gets a public property, e.g. _turkish becomes Turkish.
    // The generated property tells the screen when its value changes.
    [ObservableProperty] private string _turkish = "";
    [ObservableProperty] private string _english = "";
    [ObservableProperty] private string _message = "";

    public DeckViewModel(StudyBook book) => Book = book;

    // The toolkit turns this method into AddWordCommand for the XAML button.
    [RelayCommand]
    private void AddWord()
    {
        if (string.IsNullOrWhiteSpace(Turkish) || string.IsNullOrWhiteSpace(English))
        {
            Message = "Fill in both words.";
            return;
        }

        // Use Turkish casing for Turkish prompts, including dotted and dotless i.
        var culture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
        string prompt = Turkish.Trim();
        bool exists = Book.Words.Any(w => w.Turkish.ToLower(culture) == prompt.ToLower(culture));
        if (exists)
        {
            Message = "That Turkish word is already in the list.";
            return;
        }

        var word = new Word { Turkish = prompt, English = English.Trim() };
        Book.Words.Add(word);
        Book.Save();
        Message = $"Added {word.Turkish} / {word.English}.";
        Turkish = "";
        English = "";
    }

    // CommandParameter sends us the exact row that was clicked.
    [RelayCommand]
    private void RemoveWord(Word? word)
    {
        if (word == null) return;
        Book.Words.Remove(word);
        Book.Save();
        Message = $"Removed {word.Turkish}.";
    }
}
