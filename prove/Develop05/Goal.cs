using System.IO;
using System.IO.Enumeration;

class Goal
{
    private string _title;
    private string _description;
    private int _points;
    private string _filename;

    public Goal()
    {
        Console.WriteLine("What is the name of your goal?");
        _title = Console.ReadLine();
        Console.WriteLine("What is a short description of it?");
        _description = Console.ReadLine();
        Console.WriteLine("What is the amount of points associated with this goal?");
        _points = Program.Input2Int();
    }
    public virtual string GetDetailsString()
    {
            string complete = "  ";
            if (IsComplete())
            {
                complete = "X";
            }
            return $"[{complete}] {_title} ({_description})";
    }
    public void Save(string outputStream)
    {
        Console.WriteLine("What is the filename for your goal file?");
        
        using (StreamWriter outputFile = new StreamWriter(_filename))
        {
            outputFile.WriteLine(outputStream);
        }
    }
    public void Load(string inputStream)
    {
        string[] lines = System.IO.File.ReadAllLines(_filename);
        foreach (string line in lines)
        {
            string[] parts = line.Split("~");

            _title = parts[0];
            _description = parts[1];
            _points = int.Parse(parts[2]);
            _filename = parts[3];
        }
    }
    public void RecordEvent()
    {
        
    }
    public virtual bool IsComplete()
    {
            return false;
    }
}