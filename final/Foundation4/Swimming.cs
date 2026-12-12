class Swimming : Activity
{
    private int _numLaps;
    public Swimming(DateOnly date, int length, int numLaps) : base(date, length)
    {
        _numLaps = numLaps;
    }
    public override double Distance()
    {
        double distance = _numLaps * 50 / 1000.0 * 0.62;
        return distance;
    }
    public override double Speed()
    {
        double speed = (Distance() / _length) * 60;
        return speed;
    }
    public override double Pace()
    {
        double pace = _length / Distance();
        return pace;
    }
}