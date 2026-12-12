class Address
{
    private string _streetAddress;
    private string _city;
    private string _state;
    private string _country;
    public Address(string streetAddress, string city, string state, string country)
    {
        _streetAddress = streetAddress;
        _city = city;
        _state = state;
        _country = country;
    }
    public bool IsInUsa()
    {
        if (_country == "USA")
        {
            return true;
        }
        return false;
    }
    public string FullAddress()
    {
        string address = $"{_streetAddress}\n{_city}, {_state}, {_country}";
        return address;
    }
}