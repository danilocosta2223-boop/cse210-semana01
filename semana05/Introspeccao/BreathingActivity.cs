using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine("Inspire...");
            ShowCountdown(4);

            Console.WriteLine("Expire...");
            ShowCountdown(4);
        }

        DisplayEndingMessage();
    }
}
