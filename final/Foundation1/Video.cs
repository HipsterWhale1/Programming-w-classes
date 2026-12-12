class Video
{
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int length, List<Comment> comments)
    {
        _title = title;
        _author = author;
        _length = length;
        _comments = comments;
    }
    public int CommentCount()
    {
        return _comments.Count;
    }

    public void Print()
    {
        Console.WriteLine($"{_title}: {_length} seconds duration, uploaded by {_author}");
        Console.WriteLine($"There are {CommentCount()} comments: ");
        foreach (Comment comment in _comments)
        {
            comment.Print();
        }
    }
}