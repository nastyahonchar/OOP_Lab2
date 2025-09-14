using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter numbers: ");
        int[] numbers = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        Console.WriteLine("Enter difference: ");
        int diff = int.Parse(Console.ReadLine());
        int count = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            for (int j = i + 1; j < numbers.Length; j++)
            {
                if (Math.Abs(numbers[i] - numbers[j]) == diff)
                {
                    count++;
                    Console.WriteLine($"Pair with difference {diff}: {{{numbers[i]}, {numbers[j]}}}");
                }
            }
        }

        Console.WriteLine("Total pairs: " + count);
    }
}