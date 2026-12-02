
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("        ETERNAL QUEST");
            Console.WriteLine("==============================");
            Console.WriteLine();

            DisplayPlayerInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("1. List Goal Names");
            Console.WriteLine("2. List Goal Details");
            Console.WriteLine("3. Create New Goal");
            Console.WriteLine("4. Record Goal Event");
            Console.WriteLine("5. Save Goals");
            Console.WriteLine("6. Load Goals");
            Console.WriteLine("7. Quit");
            Console.WriteLine();

            Console.Write("Select a choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ListGoalNames();
                    break;

                case "2":
                    ListGoalDetails();
                    break;

                case "3":
                    CreateGoal();
                    break;

                case "4":
                    RecordEvent();
                    break;

                case "5":
                    SaveGoals();
                    break;

                case "6":
                    LoadGoals();
                    break;

                case "7":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine("Thank you for playing Eternal Quest!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            if (running)
            {
                Console.WriteLine();
                Console.WriteLine("Press ENTER to continue.");
                Console.ReadLine();
            }
        }
    }

    public void DisplayPlayerInfo()
{
    Console.WriteLine($"Your current score is: {_score}");
    Console.WriteLine($"Your Quest Rank: {GetQuestRank()}");

    Console.WriteLine();
    Console.WriteLine("Achievements:");

    List<string> achievements = GetAchievements();

    if (achievements.Count == 0)
    {
        Console.WriteLine("No achievements unlocked yet.");
    }
    else
    {
        foreach (string achievement in achievements)
        {
            Console.WriteLine($"★ {achievement}");
        }
    }
}

private string GetQuestRank()
{
    if (_score >= 3000)
    {
        return "Eternal Champion";
    }
    else if (_score >= 1500)
    {
        return "Dedicated Disciple";
    }
    else if (_score >= 500)
    {
        return "Faithful Seeker";
    }
    else
    {
        return "Beginner Adventurer";
    }
}

private List<string> GetAchievements()
{
    List<string> achievements = new List<string>();

    if (_score >= 500)
    {
        achievements.Add("First Steps - Earned 500 points");
    }

    if (_score >= 1500)
    {
        achievements.Add("Quest Master - Earned 1,500 points");
    }

    if (_score >= 3000)
    {
        achievements.Add("Eternal Champion - Earned 3,000 points");
    }

    return achievements;
}
    public void ListGoalNames()
    {
        Console.WriteLine();
        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        Console.WriteLine();
        Console.WriteLine("Your Goals:");

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}"
            );
        }
    }

    public void CreateGoal()
    {
        Console.Clear();

        Console.WriteLine("Create a New Goal");
        Console.WriteLine();

        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.WriteLine();

        Console.Write("Select a goal type: ");
        string choice = Console.ReadLine();

        if (choice != "1" && choice != "2" && choice != "3")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string shortName = Console.ReadLine();

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        Console.Write("What is the number of points associated with this goal? ");
        int points = int.Parse(Console.ReadLine());

        Goal goal = null;

        switch (choice)
        {
            case "1":
                goal = new SimpleGoal(
                    shortName,
                    description,
                    points
                );
                break;

            case "2":
                goal = new EternalGoal(
                    shortName,
                    description,
                    points
                );
                break;

            case "3":
                Console.Write("How many times must this goal be accomplished? ");
                int target = int.Parse(Console.ReadLine());

                Console.Write("What is the bonus for completing it? ");
                int bonus = int.Parse(Console.ReadLine());

                goal = new ChecklistGoal(
                    shortName,
                    description,
                    points,
                    target,
                    bonus
                );
                break;
        }

        _goals.Add(goal);

        Console.WriteLine();
        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record yet.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Which goal did you accomplish?");

        ListGoalNames();

        Console.WriteLine();
        Console.Write("Enter the number of the goal: ");

        int selection = int.Parse(Console.ReadLine());

        if (selection < 1 || selection > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        Goal selectedGoal = _goals[selection - 1];

        bool wasComplete = selectedGoal.IsComplete();

        selectedGoal.RecordEvent();

        if (!wasComplete)
        {
            _score += selectedGoal.GetPoints();

            Console.WriteLine();
            Console.WriteLine(
                $"Congratulations! You earned {selectedGoal.GetPoints()} points!"
            );

            if (selectedGoal is ChecklistGoal)
            {
                ChecklistGoal checklist = (ChecklistGoal)selectedGoal;

                if (checklist.IsComplete())
                {
                    _score += checklist.GetBonus();

                    Console.WriteLine(
                        $"You also earned a bonus of {checklist.GetBonus()} points!"
                    );
                }
            }
        }
        else
        {
            Console.WriteLine("This goal has already been completed.");
        }
    }

    public void SaveGoals()
    {
        using (StreamWriter outputFile = new StreamWriter("goals.txt"))
        {
            outputFile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(
                    goal.GetStringRepresentation()
                );
            }
        }

        Console.WriteLine();
        Console.WriteLine("Goals and score saved successfully!");
    }

    public void LoadGoals()
    {
        string filename = "goals.txt";

        if (!File.Exists(filename))
        {
            Console.WriteLine();
            Console.WriteLine("No saved goals file was found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("The saved file is empty.");
            return;
        }

        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(':', 2);

            string goalType = parts[0];
            string[] details = parts[1].Split('|');

            string shortName = details[0];
            string description = details[1];
            int points = int.Parse(details[2]);

            Goal goal = null;

            switch (goalType)
            {
                case "SimpleGoal":
                    bool isComplete = bool.Parse(details[3]);

                    SimpleGoal simpleGoal = new SimpleGoal(
                        shortName,
                        description,
                        points
                    );

                    if (isComplete)
                    {
                        simpleGoal.RecordEvent();
                    }

                    goal = simpleGoal;
                    break;

                case "EternalGoal":
                    goal = new EternalGoal(
                        shortName,
                        description,
                        points
                    );
                    break;

                case "ChecklistGoal":
                    int amountCompleted = int.Parse(details[3]);
                    int target = int.Parse(details[4]);
                    int bonus = int.Parse(details[5]);

                    ChecklistGoal checklistGoal = new ChecklistGoal(
                        shortName,
                        description,
                        points,
                        target,
                        bonus
                    );

                    for (int j = 0; j < amountCompleted; j++)
                    {
                        checklistGoal.RecordEvent();
                    }

                    goal = checklistGoal;
                    break;
            }

            if (goal != null)
            {
                _goals.Add(goal);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Goals and score loaded successfully!");
    }
}
