using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Queue<string> turnQueue = new Queue<string>();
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
        // Wypisz aktualną kolejkę
    }

    static void NextTurn(Queue<string> queue)
    {
        // Dokończ:
        // 1) zdejmij pierwszego (Dequeue)
        // 2) wypisz kto ma turę
        // 3) dodaj go na koniec (Enqueue)
    }
}
