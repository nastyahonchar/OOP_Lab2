using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter array: ");
        int[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();

        int bestStart = 0, bestLen = 1;
        int start = 0, len = 1;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] == arr[i - 1])
            {
                len++;
            }
            else
            {
                start = i;
                len = 1;
            }

            if (len > bestLen)
            {
                bestLen = len;
                bestStart = start;
            }
        }

        for (int i = bestStart; i < bestStart + bestLen; i++)
        {
            Console.Write(arr[i] + " ");
        }
        Console.WriteLine();
    }
}