using System.Collections.ObjectModel;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using WordSteps.Models;

namespace WordSteps.Services;

// These are the two lists we keep in a single local JSON file.
public class StudyData
{
    public ObservableCollection<Word> Words { get; set; } = new();
    public ObservableCollection<Attempt> Attempts { get; set; } = new();
}

public partial class StudyBook : ObservableObject
{
    private readonly string _path = Path.Combine(FileSystem.AppDataDirectory, "study.json");
    private readonly StudyData _data = new();
    private bool _readFailed;

    public ObservableCollection<Word> Words => _data.Words;
    public ObservableCollection<Attempt> Attempts => _data.Attempts;

    [ObservableProperty] private string _warning = "";

    public StudyBook()
    {
        try
        {
            // First run only. An intentionally empty saved list stays empty.
            if (!File.Exists(_path))
            {
                Words.Add(new Word { Turkish = "kitap", English = "book" });
                Words.Add(new Word { Turkish = "okul", English = "school" });
                Words.Add(new Word { Turkish = "kalem", English = "pencil" });
                return;
            }

            string text = File.ReadAllText(_path);
            var saved = JsonSerializer.Deserialize<StudyData>(text);
            if (saved?.Words == null || saved.Attempts == null ||
                saved.Words.Any(w => w == null || string.IsNullOrWhiteSpace(w.Turkish)
                    || string.IsNullOrWhiteSpace(w.English)) ||
                saved.Attempts.Any(a => a == null || a.Total <= 0))
                throw new InvalidDataException();

            _data = saved;
        }
        catch (Exception ex)
        {
            // Never overwrite an unreadable file with an empty collection.
            System.Diagnostics.Debug.WriteLine(ex);
            _readFailed = true;
            Warning = "Could not read study.json. Changes are temporary until you repair the file and restart.";
        }
    }

    public void Save()
    {
        if (_readFailed) return;
        try
        {
            // Small classroom dataset. Finish the temporary copy before replacing the old file.
            string text = JsonSerializer.Serialize(_data);
            File.WriteAllText(_path + ".tmp", text);
            File.Move(_path + ".tmp", _path, true);
            Warning = "";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            Warning = "Could not save. Your changes are in memory only. Check disk space and try again.";
        }
    }
}
