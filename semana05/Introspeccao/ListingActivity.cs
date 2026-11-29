using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes?",
        "Quem você ajudou esta semana?"
    };

    public ListingActivity()
        : base(
            "Atividade de Listagem",
            "Liste o máximo de itens possível."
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

        Console.WriteLine(
            "Comece a listar itens:"
        );

        int count = 0;

        DateTime endTime =
            DateTime.Now.AddSeconds(_duration);

        while (DateTime.Now < endTime)
        {
            Console.Write("> ");
            Console.ReadLine();
            count++;
        }

        Console.WriteLine(
            $"Você listou {count} itens."
        );

        DisplayEndingMessage();
    }
}
