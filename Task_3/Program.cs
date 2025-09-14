using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter array (length must be a multiple of 4): ");
        int[] arr = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();
        int k = arr.Length / 4;
        int n = arr.Length;
        int[] top = new int[2 * k];
        int[] bottom = new int[2 * k];
        int[] sum = new int[2 * k];

        for (int i = 0; i < k; i++)
        {
            top[i] = arr[k - 1 - i];
            top[i + k] = arr[n - 1 - i];
        }

        for (int i = 0; i < 2 * k; i++)
        {
            bottom[i] = arr[k + i];
        }

        for (int i = 0; i < 2 * k; i++)
        {
            sum[i] = top[i] + bottom[i];
        }

        Console.WriteLine("Result: ");
        for (int i = 0; i < sum.Length; i++)
        {
            Console.WriteLine(sum[i] + " ");
        }
        
    }
}