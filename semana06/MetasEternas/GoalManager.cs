using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new();
    private int _score = 0;

    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void ListGoals()
    {
        Console.WriteLine();

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}"
            );
        }
    }

    public void RecordEvent()
    {
        ListGoals();

        Console.Write(
            "Qual meta deseja registrar? "
        );

        int choice =
            int.Parse(Console.ReadLine());

        int points =
            _goals[choice - 1].RecordEvent();

        _score += points;

        Console.WriteLine(
            $"Você ganhou {points} pontos!"
        );
    }

    public void ShowScore()
    {
        Console.WriteLine(
            $"Pontuação atual: {_score}"
        );
    }

    public void SaveGoals()
    {
        using StreamWriter output =
            new StreamWriter("metas.txt");

        output.WriteLine(_score);

        foreach (Goal goal in _goals)
        {
            output.WriteLine(
                goal.GetStringRepresentation()
            );
        }

        Console.WriteLine(
            "Metas salvas."
        );
    }

    public void LoadGoals()
    {
        if (!File.Exists("metas.txt"))
        {
            Console.WriteLine(
                "Arquivo não encontrado."
            );

            return;
        }

        string[] lines =
            File.ReadAllLines("metas.txt");

        Console.WriteLine(
            "Metas carregadas."
        );
    }
}
