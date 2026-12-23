namespace WordSteps.Models;

// Save the total too, since the number of words can change later.
public class Attempt
{
    public DateTime When { get; set; }
    public int Correct { get; set; }
    public int Total { get; set; }
    public string Review { get; set; } = "";

    // Multiplying by 100.0 forces floating-point arithmetic.
    public double Percentage => Total == 0 ? 0 : Correct * 100.0 / Total;
    public string Score => $"{Correct}/{Total}   ·   {Percentage:F0}%";
    public string DateLabel => When.ToString("dd MMM yyyy   HH:mm");
}
