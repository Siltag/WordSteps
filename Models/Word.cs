namespace WordSteps.Models;

// One object represents one vocabulary pair.
public class Word
{
    public string Turkish { get; set; } = "";
    public string English { get; set; } = "";

    // This rule works without a screen. "  BOOK " and "book" both pass.
    public bool IsCorrect(string answer)
    {
        return English.Equals(answer.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
