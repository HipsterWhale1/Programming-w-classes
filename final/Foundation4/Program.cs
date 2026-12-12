using System;

class Program
{
    static List<Activity> _activities = new List<Activity>();
    static void Main(string[] args)
    {
        PopulateActivities();
        DisplayActivities();
    }
    static void PopulateActivities()
    {
        _activities.Add(new Running(new DateOnly(2026, 12, 10), 30, 3.5));
        _activities.Add(new Cycling(new DateOnly(2026, 12, 11), 45, 16.0));
        _activities.Add(new Swimming(new DateOnly(2026, 12, 12), 40, 20));
    }
    static void DisplayActivities()
    {
        foreach (Activity activity in _activities)
        {
            Console.WriteLine(activity.Summary());
        }
    }
}