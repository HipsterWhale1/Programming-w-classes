class ChecklistGoal : Goal
{
    int _bonus;
    int _numGoal;
    int _numCompleted;
    public ChecklistGoal(string title, string description, int points, int bonus, int numGoal, int numCompleted = 0) : base(title, description, points)
    {
       _bonus = bonus;
       _numGoal = numGoal;
       _numCompleted = numCompleted;
    }
    public override string GetDetailsString()
    {
        string baseDescription = base.GetDetailsString();
        string detailsString = $"{baseDescription} -- currently completed: {_numCompleted}/{_numGoal}";
        return detailsString;
    }
    public override bool IsComplete()
    {
        if (_numCompleted >= _numGoal)
        {
            return true;
        }
        return false;
    }
    public override int Event()
    {
        int points = base.Event();
        _numCompleted += 1;
        if (_numCompleted >= _numGoal)
        {
            Console.WriteLine($"Congratulations!!! You have also completed the checklist! You earned {_bonus} bonus points!");
            points+= _bonus;
        }
        return points;
    }
    public override string GetSaveString()
    {
        string detailsString = base.GetSaveString();
        detailsString += $"~{_bonus}~{_numGoal}~{_numCompleted}";
        return detailsString;
    }
}