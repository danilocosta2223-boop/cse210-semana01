using System;

class Program
{
    static void Main(string[] args)
    {
        int choice = 0;

        while (choice != 4)
        {
            Console.Clear();

            Console.WriteLine("Menu");
            Console.WriteLine("1. Respiração");
            Console.WriteLine("2. Reflexão");
            Console.WriteLine("3. Listagem");
            Console.WriteLine("4. Sair");

            Console.Write("Escolha: ");

            choice = int.Parse(Console.ReadLine());

            if (choice == 1)
            {
                new BreathingActivity().Run();
            }
            else if (choice == 2)
            {
                new ReflectionActivity().Run();
            }
            else if (choice == 3)
            {
                new ListingActivity().Run();
            }
        }
    }
}
