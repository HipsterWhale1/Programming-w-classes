class EternalGoal : Goal
{
    int _streak = 0;
    public EternalGoal(string title, string description, int points, int streak = 0) : base(title, description, points)
    {
        _streak = streak;
    }
    public override int Event()
    {
        int points = base.Event();
        Console.WriteLine("Did you miss a day for this goal? y/n");
        while (true)
        {
            string response = Console.ReadLine();
            if (response == "y")
            {
                Console.WriteLine($"Oh no! You broke your streak of {_streak}!");
                _streak = 0;
                break;
            }
            else if (response == "n")
            {
                _streak++;
                Console.WriteLine($"Congrats! Your streak is {_streak}! You earned {_streak} bonus points!");
                points += _streak;
                break;
            }
        }
        return points;
    }
    public override string GetSaveString()
    {
        string detailsString = base.GetSaveString();
        detailsString += "~" + _streak;
        return detailsString;
    }
}