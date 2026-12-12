class Cycling : Activity
{
    private double _speed;
    public Cycling(DateOnly date, int length, double speed) : base(date, length)
    {
        _speed = speed;
    }
    public override double Distance()
    {
        double distance = (_length / 60.0) * _speed;
        return distance;
    }
    public override double Speed()
    {
        return _speed;
    }
    public override double Pace()
    {
        double pace = 60 / _speed;
        return pace;
    }
}