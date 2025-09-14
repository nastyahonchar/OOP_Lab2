using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter array: ");
        int[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        Console.WriteLine("Enter number of rotations: ");
        int rotations = int.Parse(Console.ReadLine());
        int n = arr.Length;
        int[] sum = new int[n];

        for (int k = 0; k < rotations; k++)
        {
            int[] rotated = new int[n];

            for (int i = 0; i < n; i++)
            {
                int newPosition = (i + 1) % n;
                rotated[newPosition] = arr[i];
            }

            for (int i = 0; i < n; i++)
            {
                sum[i] += rotated[i];
            }

            arr = rotated;
        }
        
        Console.WriteLine(string.Join(" ", sum));
    }
}