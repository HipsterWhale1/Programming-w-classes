class Reception : Event
{
    private List<string> _rsvp = new List<string>();
    public Reception(string title, string description, DateOnly date, TimeOnly time, Address address, List<string> rsvp) : base(title, description, date, time, address)
    {
        _rsvp = rsvp;
    }
    protected override string SpecificDetails()
    {
        string details = $"{_rsvp.Count} people have RSVP'd: ";
        foreach (string email in _rsvp)
        {
            details += $"{email}, ";
        }
        details = details[..^2];
        return details;
    }
}
