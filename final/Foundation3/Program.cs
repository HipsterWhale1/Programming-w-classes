using System;

class Program
{
    static List<Event> _events = new List<Event>();
    static void Main()
    {
        PopulateEvents();
        DisplayEvents();
    }
    static void PopulateEvents()
    {
        Address lectureAddress = new Address("525 S Center St", "Rexburg", "ID", "USA");
        _events.Add(new Lecture(
            "Formal Verification and the Future of AI",
            "An exploration of automated theorem provers and neural network verification.",
            new DateOnly(2027, 2, 18),
            new TimeOnly(18, 30),
            lectureAddress,
            "Dr. Elena Rostova",
            250
        ));
        Address outdoorAddress = new Address("100 N 2nd W", "Rexburg", "ID", "USA");
        _events.Add(new OutdoorEvent(
            "Summer Solstice Stargazing & Telescope Night",
            "Guided deep-sky observation and astrophotography workshop at the park.",
            new DateOnly(2027, 6, 21),
            new TimeOnly(21, 0),
            outdoorAddress,
            "Clear skies, 58°F with light breeze"
        ));
        Address receptionAddress = new Address("840 W Main St", "Boise", "ID", "USA");
        List<string> rsvpEmails = new()
        {
            "jordan.taylor@example.com",
            "claire.beaumont@example.com",
            "marcus.bennett@example.com",
            "aria.chen@example.com"
        };
        _events.Add(new Reception(
            "Spring Software Engineering Showcase",
            "Evening networking mixer and project demo gallery for graduating developers.",
            new DateOnly(2027, 4, 15),
            new TimeOnly(19, 0),
            receptionAddress,
            rsvpEmails
        ));
    }
    static void DisplayEvents()
    {
        int count = 1;
        foreach (Event currentEvent in _events)
        {
            Console.WriteLine($"Event {count}:");
            Console.WriteLine($"Standard details: {currentEvent.StandardDetails()}");
            Console.WriteLine($"Full details: {currentEvent.FullDetails()}");
            Console.WriteLine($"Short Description: {currentEvent.ShortDescription()}");
            Console.Write("\n");
            count++;
        }
    }
}