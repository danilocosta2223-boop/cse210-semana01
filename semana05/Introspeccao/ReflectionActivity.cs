using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Pense em uma ocasião em que você ajudou alguém.",
        "Pense em uma ocasião em que você fez algo difícil.",
        "Pense em uma ocasião em que demonstrou coragem."
    };

    private List<string> _questions = new List<string>
    {
        "Por que essa experiência foi importante?",
        "O que você aprendeu?",
        "Como você se sentiu?",
        "O que faria diferente?"
    };

    public ReflectionActivity()
        : base(
            "Atividade de Reflexão",
            "Reflita sobre momentos importantes."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Random random = new Random();

        Console.WriteLine(
            _prompts[random.Next(_prompts.Count)]
        );

        DateTime endTime =
            DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();

            Console.WriteLine(
                _questions[random.Next(_questions.Count)]
            );

            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}
