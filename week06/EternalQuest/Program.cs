using System;

class Program
{
    static void Main(string[] args)
    {
        // CREATIVITY ENHANCEMENTS:
        // Added a Quest Rank and Achievement System.
        // Players receive different ranks based on their accumulated
        // points, and unlock achievement milestones at 500, 1500,
        // and 3000 points.
        // Both ranks and achievements update automatically and are
        // recalculated when saved progress is loaded.

        GoalManager goalManager = new GoalManager();

        goalManager.Start();
    }
}