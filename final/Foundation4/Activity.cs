abstract class Activity
{
    private DateOnly _date;
    protected int _length; //this is time in minutes
    public Activity(DateOnly date, int length)
    {
        _date = date;
        _length = length;
    }
    public abstract double Distance();

    public abstract double Speed();

    public abstract double Pace();

    public string Summary()
    {
        string summary = $"{_date:dd MMM yyyy} {this.GetType().Name} ({_length} min)- Distance {Math.Round(Distance(), 2)} miles, Speed {Math.Round(Speed(), 2)} mph, Pace: {Math.Round(Pace(), 2)} min per mile";
        return summary;
    }
}