using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter array: ");
        int[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        int maxCount = 0;
        int mostFrequent = arr[0];

        for (int i = 0; i < arr.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < arr.Length; j++)
            {
                if (arr[j] == arr[i])
                    count++;
            }

            if (count > maxCount)
            {
                maxCount = count;
                mostFrequent = arr[i];
            }
        }

        Console.WriteLine($"Number {mostFrequent} appears most frequent ({maxCount} times)");
    }
}