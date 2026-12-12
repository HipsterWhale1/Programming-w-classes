class Lecture : Event
{
    private string _speaker;
    private int _capacity;
    public Lecture(string title, string description, DateOnly date, TimeOnly time, Address address, string speaker, int capacity) : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    protected override string SpecificDetails()
    {
        string details = $"{_speaker} is speaking, max capacity is {_capacity}";
        return details;
    }
}