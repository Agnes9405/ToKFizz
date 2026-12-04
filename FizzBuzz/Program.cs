using System;

class Program
{
    static void Main()
    {
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return;

        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 3)
            return;

        int x = int.Parse(parts[0]);
        int y = int.Parse(parts[1]);
        int n = int.Parse(parts[2]);

        for (int i = 1; i <= n; i++)
        {
            if (i % x == 0 && i % y == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (i % x == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (i % y == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(i);
            }
        }
    }
}