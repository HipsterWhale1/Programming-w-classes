class SimpleGoal : Goal
{
    bool _completed = false;
    public SimpleGoal(string title, string description, int points, bool completed = false) : base(title, description, points)
    {
        _completed = completed;
    }
    public override string GetSaveString()
    {
        string detailsString = base.GetSaveString();
        detailsString += "~" + _completed;
        return detailsString;
    }
    public override bool IsComplete()
    {
        return _completed;
    }
    public override int Event()
    {
        _completed = true;
        return base.Event();
    }
}