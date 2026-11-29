using System.Collections.Generic;

class Lekcja15Program
{
    static void Main()
    {
        Queue<string> turnQueue = new();
        turnQueue.Enqueue("Gracz");
        turnQueue.Enqueue("Goblin");
        turnQueue.Enqueue("Smok");

        while (true)
        {
            Console.Clear();
            PrintQueue(turnQueue);

            Console.WriteLine("\nENTER = następna tura | Q = wyjście");
            var key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Q)
                break;

            if (key.Key == ConsoleKey.Enter)
            {
                NextTurn(turnQueue);
                Console.WriteLine("\nNaciśnij dowolny klawisz...");
                Console.ReadKey(true);
            }
        }
    }

    static void PrintQueue(Queue<string> queue)
    {
        Console.WriteLine("Kolejka tur:");

        foreach (string name in queue)
        {
            Console.WriteLine("- " + name);
        }
    }

    static void NextTurn(Queue<string> queue)
    {
        string current = queue.Dequeue();
        Console.WriteLine("Tura: " + current);
        queue.Enqueue(current);
    }
}
