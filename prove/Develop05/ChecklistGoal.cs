class ChecklistGoal : Goal
{
    int _bonus;
    int _numGoal;
    int _numCompleted;
    public ChecklistGoal() : base()
    {
        Console.WriteLine("How many times does this goal need to be accomplished for a bonus?");
        _numGoal = Program.Input2Int();
        Console.WriteLine("What is the bonus for accomplishing it that many times?");
        _bonus = Program.Input2Int();
    }
    public override string GetDetailsString()
    {
        string baseDescription = base.GetDetailsString();
        return $"{baseDescription} -- currently completed: {_numCompleted}/{_numGoal}";
    }
    public override bool IsComplete()
    {
        if (_numCompleted >= _numGoal)
        {
            return true;
        }
        else return false;
    }
}