using System;
using System.Threading;

class Program
{
    static private List<Goal> _goals = new List<Goal>();
    static private int _points;

    public string _fileName = "goals.txt";
    static int _sleepTime = 1500;

    static public void Main()
    {
        Menu();
    }
    static public void Menu()
    {
        Console.WriteLine("Welcome to the eternal goals program!");
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"You have {_points} points.\n");
            Console.WriteLine($"Menu Options:\n" +
                                    "\t1. create new goal\n" +
                                    "\t2. list goals\n" +
                                    "\t3. save goals\n" +
                                    "\t4. load goals\n" +
                                    "\t5. record event\n" +
                                    "\t6. quit");
            Console.WriteLine($"Select a number choice from the menu above: ");
            int action = Input2Int();
            if (action == 1)
            {
                ChooseGoal();
                Console.WriteLine("New goal created!");
                Thread.Sleep(_sleepTime);
            }
            else if (action == 2)
            {
                Console.WriteLine("display goals");
                DisplayGoals();
            }
            else if (action == 3)
            {
                Console.Write("save goals");
                Console.Write(" was selected");
            }
            else if (action == 4)
            {
                Console.Write("load goals");
                Console.Write(" was selected");
            }
            else if (action == 5)
            {
                Console.Write("record event");
                Console.Write(" was selected");2
            }
            else if (action == 6)
            {
                Console.WriteLine("Thanks for participating!");
                return;
            }
            //Console.Clear();
        }
    }
    static private void ChooseGoal()
    {
        Console.Write("The types of goals are:\n" +
                            "\t1. Simple goal\n" +
                            "\t2. Eternal goal\n" +
                            "\t3. Checklist goal\n");
        Console.WriteLine("Which type of goal would you like to create? ");
        while (true)
        {
            int choice = Input2Int();
            if (choice == 1)
            {
                _goals.Add(new SimpleGoal());
                return;
            }
            else if (choice == 2)
            {
                _goals.Add(new EternalGoal());
                return;
            }
            if (choice == 3)
            {
                _goals.Add(new ChecklistGoal());
                return;
            }
        }
    }
    static public void DisplayGoals()
    {
        Console.WriteLine("The goals are:");
        int i = 1;
        if (_goals.Count == 0)
        {
            Console.WriteLine($"Theres currently no goals. You can add some from menu!");
            Thread.Sleep(_sleepTime);
            return;
        }
        foreach (Goal goal in _goals)
        {
            string goalDisplay = goal.GetDetailsString();
            Console.WriteLine($"\t{i}. {goalDisplay}");
            i++;
        }
    }
    static public int Input2Int()
    //can only be used after writeline(), it erases the prompt if write() is used
    {
        int number;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out number))
            {
                return number;
            }
            Console.SetCursorPosition(0, Console.CursorTop - 1);
            Console.Write(new string(' ', Console.WindowWidth - 1));
            Console.SetCursorPosition(0, Console.CursorTop);
        }
    }
}