class Running : Activity
{
    private double _distance;
    public Running(DateOnly date, int length, double distance) : base(date, length)
    {
        _distance = distance;
    }
    public override double Distance()
    {
        return _distance;
    }
    public override double Speed()
    {
        double speed = (Distance() / _length) * 60;
        return speed;
    }
    public override double Pace()
    {
        double pace = 60 / Speed();
        return pace;
    }
}