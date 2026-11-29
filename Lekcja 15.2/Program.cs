using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> moves = new Stack<string>();

        Console.WriteLine("Ruchy: w/a/s/d | undo = cofnij | exit = zakończ\n");

        while (true)
        {
            Console.Write("Komenda: ");
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "exit")
                break;

            if (input == "undo")
            {
                UndoMove(moves);
                PrintStack(moves);
                Console.WriteLine();
                continue;
            }

            if (input == "w" || input == "a" || input == "s" || input == "d")
            {
                moves.Push(input);
                Console.WriteLine("Dodano ruch: " + input);
                PrintStack(moves);
                Console.WriteLine();
                continue;
            }

            Console.WriteLine("Nieznana komenda.\n");
        }
    }

    static void PrintStack(Stack<string> stack)
    {
        // Wyświetl historię ruchów
    }

    static void UndoMove(Stack<string> stack)
    {
        if (stack.Count == 0)
        {
            Console.WriteLine("Brak ruchów do cofnięcia.");
        }
        else
        {
            string undoneMove = stack.Pop();
            Console.WriteLine("Cofnięto ruch: " + undoneMove);
        }
    }
}
