using WordSteps.Views;

namespace WordSteps;

public partial class AppShell : Shell
{
    public AppShell(DeckPage deck, QuizPage quiz, ResultsPage results)
    {
        InitializeComponent();
        DeckTab.Content = deck;
        QuizTab.Content = quiz;
        ResultsTab.Content = results;
    }
}
