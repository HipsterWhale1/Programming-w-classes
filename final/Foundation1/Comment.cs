class Comment
{
    private string _name;
    private string _text;
    public Comment(string name, string text)
    {
        _name = name;
        _text = text;
    }
    public void Print()
    {
        Console.WriteLine($"\t{_text} - commented by {_name}");
    }
}