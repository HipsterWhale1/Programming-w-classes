class Event
{
    private string _title;
    private string _description;
    private DateOnly _date;
    private TimeOnly _time;
    private Address _address;
    public Event(string title, string description, DateOnly date, TimeOnly time, Address address)
    {
        _title = title;
        _description = description;
        _date = date;
        _time = time;
        _address = address;
    }
    public string StandardDetails()
    {
        string details = $"{_title}: {_description}\n{_date}, {_time}\n{_address.FullAddress()}";
        return details;
    }
    public string FullDetails()
    {
        string details = $"{StandardDetails()}\n{this.GetType().Name} - {SpecificDetails()}";
        return details;
    }
    public string ShortDescription()
    {
        string description = $"{this.GetType().Name}: {_title}, {_date}";
        return description;
    }
    protected virtual string SpecificDetails()
    {
        return "";
    }
}