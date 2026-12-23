using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using WordSteps.Models;
using WordSteps.Services;

namespace WordSteps.ViewModels;

public partial class QuizViewModel : ObservableObject
{
    public StudyBook Book { get; }

    // These fields remember the round between button clicks.
    private List<Word> _round = new();
    private readonly List<string> _mistakes = new();
    private int _index;
    private int _correct;

    [ObservableProperty] private string _prompt = "Ready to practise?";
    [ObservableProperty] private string _answer = "";
    [ObservableProperty] private string _feedback = "Type the English translation for each Turkish word.";
    [ObservableProperty] private string _progress = "Start a new round";
    [ObservableProperty] private bool _canStart = true;
    [ObservableProperty] private bool _canAnswer;
    [ObservableProperty] private bool _canContinue;
    [ObservableProperty] private string _nextLabel = "Next word";

    public QuizViewModel(StudyBook book) => Book = book;

    [RelayCommand]
    private void Start()
    {
        // Freeze membership for this round. Edits on the first page apply next time.
        _round = Book.Words.ToList();
        if (_round.Count == 0)
        {
            Prompt = "No words yet";
            Progress = "Your list is empty";
            Feedback = "Add a word on My words, then start again.";
            return;
        }

        _index = 0;
        _correct = 0;
        _mistakes.Clear();
        CanStart = false;
        ShowWord();
    }

    private void ShowWord()
    {
        // The first list index is 0, but the user sees question 1.
        Progress = $"Word {_index + 1} of {_round.Count}";
        Prompt = _round[_index].Turkish;
        Answer = "";
        Feedback = "";
        CanAnswer = true;
        CanContinue = false;
    }

    [RelayCommand]
    private void Check()
    {
        // Prevent a second click from scoring a question twice.
        if (!CanAnswer) return;
        if (string.IsNullOrWhiteSpace(Answer))
        {
            Feedback = "Please type an answer first.";
            return;
        }

        Word current = _round[_index];
        if (current.IsCorrect(Answer))
        {
            _correct++;
            Feedback = "Correct!";
        }
        else
        {
            Feedback = $"The expected answer is {current.English}.";
            _mistakes.Add($"{current.Turkish} = {current.English}");
        }

        CanAnswer = false;
        NextLabel = _index == _round.Count - 1 ? "Finish round" : "Next word";
        CanContinue = true;
    }

    [RelayCommand]
    private void Next()
    {
        if (!CanContinue) return;
        _index++;
        if (_index < _round.Count)
        {
            ShowWord();
            return;
        }

        // Only a completed round goes into the results list.
        var result = new Attempt
        {
            When = DateTime.Now,
            Correct = _correct,
            Total = _round.Count,
            Review = _mistakes.Count == 0 ? "All correct!" : "Review: " + string.Join(", ", _mistakes)
        };

        Book.Attempts.Insert(0, result);
        Book.Save();
        Progress = "Round complete";
        Prompt = result.Score;
        Feedback = result.Review;
        Answer = "";
        CanContinue = false;
        CanStart = true;
    }
}
