using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        manager.AddGoal(
            new SimpleGoal(
                "Correr uma maratona",
                "Completar a maratona",
                1000)
        );

        manager.AddGoal(
            new EternalGoal(
                "Ler as escrituras",
                "Ler diariamente",
                100)
        );

        manager.AddGoal(
            new ChecklistGoal(
                "Ir ao templo",
                "Completar 10 visitas",
                50,
                10,
                500)
        );

        Console.WriteLine("Metas Eternas");
        Console.WriteLine();

        foreach (Goal goal in manager.GetGoals())
        {
            Console.WriteLine(goal.GetDetailsString());
        }

        Console.WriteLine();
        Console.WriteLine($"Pontuação: {manager.GetScore()}");
    }
}
