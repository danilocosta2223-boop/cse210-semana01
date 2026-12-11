using System;

// Funcionalidade extra:
// Adicionado sistema de pontuação acumulada.
// O usuário pode criar metas,
// registrar eventos e salvar progresso.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager =
            new GoalManager();

        int option = 0;

        while (option != 7)
        {
            Console.WriteLine();
            Console.WriteLine(
                "===== METAS ETERNAS ====="
            );

            Console.WriteLine(
                "1. Criar Meta Simples"
            );

            Console.WriteLine(
                "2. Criar Meta Eterna"
            );

            Console.WriteLine(
                "3. Criar Meta Checklist"
            );

            Console.WriteLine(
                "4. Listar Metas"
            );

            Console.WriteLine(
                "5. Registrar Evento"
            );

            Console.WriteLine(
                "6. Salvar"
            );

            Console.WriteLine(
                "7. Sair"
            );

            Console.Write("Escolha: ");

            option =
                int.Parse(Console.ReadLine());

            if (option == 1)
            {
                Console.Write("Nome: ");
                string name =
                    Console.ReadLine();

                Console.Write("Descrição: ");
                string description =
                    Console.ReadLine();

                Console.Write("Pontos: ");
                int points =
                    int.Parse(Console.ReadLine());

                manager.AddGoal(
                    new SimpleGoal(
                        name,
                        description,
                        points
                    )
                );
            }

            else if (option == 2)
            {
                Console.Write("Nome: ");
                string name =
                    Console.ReadLine();

                Console.Write("Descrição: ");
                string description =
                    Console.ReadLine();

                Console.Write("Pontos: ");
                int points =
                    int.Parse(Console.ReadLine());

                manager.AddGoal(
                    new EternalGoal(
                        name,
                        description,
                        points
                    )
                );
            }

            else if (option == 3)
            {
                Console.Write("Nome: ");
                string name =
                    Console.ReadLine();

                Console.Write("Descrição: ");
                string description =
                    Console.ReadLine();

                Console.Write("Pontos: ");
                int points =
                    int.Parse(Console.ReadLine());

                Console.Write("Meta: ");
                int target =
                    int.Parse(Console.ReadLine());

                Console.Write("Bonus: ");
                int bonus =
                    int.Parse(Console.ReadLine());

                manager.AddGoal(
                    new ChecklistGoal(
                        name,
                        description,
                        points,
                        target,
                        bonus
                    )
                );
            }

            else if (option == 4)
            {
                manager.ListGoals();
                manager.ShowScore();
            }

            else if (option == 5)
            {
                manager.RecordEvent();
            }

            else if (option == 6)
            {
                manager.SaveGoals();
            }
        }
    }
}
