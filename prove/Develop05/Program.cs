using System;
using System.Threading;

class Program
{
    // Added a level up system, which resets the points to zero but gives a multiplier for all points gained. 
    // Also added a streak for eternal goals, which adds 1 point per time completed in a row. 
    static private List<Goal> _goals = new List<Goal>();
    static private int _points;
    private const double _multiplier = 0.1;
    static private int _level = 1;
    static int _sleepTime = 1500;

    static public void Main()
    {
        Console.WriteLine("Welcome to the eternal goals program!");
        Menu();
    }
    static public void Menu()
    {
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
            int action = Input2Int(true, 1, 6);
            if (action == 1)
            {
                ChooseGoal();
                Pause(_sleepTime);
            }
            else if (action == 2)
            {
                DisplayGoals();
                Pause(_sleepTime);
                Pause();
            }
            else if (action == 3)
            {
                SaveGoals();
                Console.WriteLine("Goals saved.");
                Pause(_sleepTime);
            }
            else if (action == 4)
            {
                LoadGoals();
                Console.WriteLine("Goals loaded.");
                Pause(_sleepTime);
            }
            else if (action == 5)
            {
                DisplayGoals();
                RecordEvent();
                LevelUp();
                Pause();
            }
            else if (action == 6)
            {
                Console.WriteLine("Thanks for participating!");
                return;
            }
        }
    }
    static private void NewGoal(int goalType)
    {
        Console.WriteLine("What is the name of your goal?");
        string title = Console.ReadLine();
        Console.WriteLine("What is a short description of it?");
        string description = Console.ReadLine();
        Console.WriteLine("What is the amount of points associated with this goal?");
        int points = Program.Input2Int();
        if (goalType == 1)
        {
            _goals.Add(new SimpleGoal(title, description, points, false));
        }
        else if (goalType == 2)
        {
            _goals.Add(new EternalGoal(title, description, points));
        }
        else if (goalType == 3)
        {
            Console.WriteLine("How many times does this goal need to be accomplished for a bonus?");
            int numGoal = Program.Input2Int();
            Console.WriteLine("What is the bonus for accomplishing it that many times?");
            int bonus = Program.Input2Int();
            _goals.Add(new ChecklistGoal(title, description, points, bonus, numGoal));
        }
    }
    static private void ChooseGoal()
    {
        Console.Write("The types of goals are:\n" +
                            "\t1. Simple goal\n" +
                            "\t2. Eternal goal\n" +
                            "\t3. Checklist goal\n");
        Console.WriteLine("Which type of goal would you like to create? ");
        int choice = Input2Int(true, 1, 3);
        NewGoal(choice);
        Console.WriteLine("New goal created!");
    }
    static public void DisplayGoals()
    {
        Console.WriteLine("The goals are:");
        int i = 1;
        if (_goals.Count == 0)
        {
            Console.WriteLine($"Theres currently no goals. You can add some from menu!");
            return;
        }
        foreach (Goal goal in _goals)
        {
            string goalDisplay = goal.GetDetailsString();
            Console.WriteLine($"\t{i}. {goalDisplay}");
            i++;
        }
    }
    static public void SaveGoals()
    {
        Console.WriteLine("What is the filename for your goal file?");
        string filename = Console.ReadLine();
        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine($"{_points}~{_level}");
            foreach (Goal goal in _goals)
            {
                goal.Save(outputFile);
            }
        }
    }
    static public void LoadGoals()
    {
        Console.WriteLine("What is the filename for your goal file?");
        string filename = Console.ReadLine();
        _goals.Clear();
        List<string> lines = System.IO.File.ReadAllLines(filename).ToList();
        if (lines.Count == 0)
        {
            Console.WriteLine("The file is blank");
            return;
        }

        string[] stats = lines[0].Split("~");
        _points = int.Parse(stats[0]);
        _level = int.Parse(stats[1]);

        lines.RemoveAt(0);
        foreach (string line in lines)
        {
            string[] parts = line.Split("~");
            string type = parts[0];
            if (type == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]), bool.Parse(parts[4])));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4])));
            }
            else if (type == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]), int.Parse(parts[6])));
            }
        }
    }
    static public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals. You may add some from menu.");
            return;
        }
        Console.WriteLine("Which goal did you accomplish?");
        int completed = Input2Int(true, 1, _goals.Count) - 1;
        bool isComplete = _goals[completed].IsComplete();
        if (!isComplete)
        {
            Console.WriteLine("not complete, adding event");
            _points+= (int)(_goals[completed].Event() * (1 + (_level * _multiplier)));
        }
        else
        {
            Console.WriteLine($"{_goals[completed].GetDetailsString()} has already been completed. You may add the goal again from menu.");
        }
        return;
    }
    static public void LevelUp()
    {
        if (_points >= _level * 100)
        {
            _points = 0;
            _level += 1;
            Console.WriteLine($"Congratulations, you have leveled up!\nYou are now level {_level}, your points have been reset to zero, and your multiplier is now {1 + (_level * _multiplier)}! Reach {_level * 100} points to level up again and unlock a new multiplier!");
        }
    }
    static public void Pause(int time = 0)
    {
        if (time > 0)
        {
             Thread.Sleep(time);
             return;
        }
        Console.WriteLine("Press any key to continue");
        Console.ReadKey(true);
        return;
    }
    static public int Input2Int(bool range = false, int min = 0, int max = 0)
    //can only be used after writeline(), it erases the prompt if write() is used
    {
        int number;
        while (true)
        {
            if (int.TryParse(Console.ReadLine(), out number))
            {
                if (!range || (number >= min && number <= max))
                {
                    return number;
                }
            }
            Console.SetCursorPosition(0, Console.CursorTop - 1);
            Console.Write(new string(' ', Console.WindowWidth - 1));
            Console.SetCursorPosition(0, Console.CursorTop);
        }
    }
}