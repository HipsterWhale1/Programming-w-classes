using System.IO;

class Goal
{
    private string _title;
    private string _description;
    private int _points;

    public Goal(string title, string description, int points)
    {
        _title = title;
        _description = description;
        _points = points;
    }
    public virtual string GetDetailsString()
    {
        string complete = "  ";
        if (IsComplete())
        {
            complete = "X";
        }
        string detailsString = $"[{complete}] {_title} ({_description})";
        return detailsString;
    }
    public virtual string GetSaveString()
    {
        string saveString = $"{GetType().Name}~{_title}~{_description}~{_points}";
        return saveString;
    }
    public void Save(StreamWriter outputFile)
    {
            string saveString = GetSaveString();
            outputFile.WriteLine(saveString);
    }
    public virtual bool IsComplete()
    {
        return false;
    }
    public virtual int Event()
    {
        Console.WriteLine($"Congratulations! You have earned {_points} points!");
        return _points;
    }
}