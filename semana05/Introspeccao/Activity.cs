using System;
using System.Threading;

public class Activity
{
    protected string _name;
    protected string _description;
    protected int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"--- {_name} ---");
        Console.WriteLine(_description);
        Console.Write("Duração em segundos: ");
        _duration = int.Parse(Console.ReadLine());

        Console.WriteLine("Prepare-se para começar...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine();
        Console.WriteLine("Bom trabalho!");
        ShowSpinner(3);

        Console.WriteLine(
            $"Você concluiu {_duration} segundos da atividade {_name}."
        );

        ShowSpinner(3);
    }

    public void ShowSpinner(int seconds)
    {
        string[] spinner = { "|", "/", "-", "\\" };

        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        int counter = 0;

        while (DateTime.Now < endTime)
        {
            Console.Write(spinner[counter]);
            Thread.Sleep(250);

            Console.Write("\b \b");

            counter++;

            if (counter >= spinner.Length)
            {
                counter = 0;
            }
        }

        Console.WriteLine();
    }

    public void ShowCountdown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }
}
