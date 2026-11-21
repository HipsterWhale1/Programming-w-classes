class SimpleGoal : Goal
{
    bool _completed = false;
    public SimpleGoal() : base()
    {
        //question 1. for gemini: i dont need to override base here, becauise it should alr call the overriden IsComplete() from SimpleGoal?
    }
    public override bool IsComplete()
    {
        return _completed;
    }
}