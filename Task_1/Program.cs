using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter first array: ");
        string[] arr1 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        Console.WriteLine("Enter second array: ");
        string[] arr2 = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        int leftCount = 0, rightCount = 0;

        for (int i = 0; i < Math.Min(arr1.Length, arr2.Length); i++)
        {
            if (arr1[i] == arr2[i])
                leftCount++;
            else
                break;
        }

        for (int i = 0; i < Math.Min(arr1.Length, arr2.Length); i++)
        {
            if (arr1[arr1.Length - 1 - i] == arr2[arr2.Length - 1 - i])
                rightCount++;
            else
                break;
        }

        if (leftCount == 0 && rightCount == 0)
        {
            Console.WriteLine("No common words on the left or right");
        }
        else if (leftCount > rightCount)
        {
            Console.WriteLine("The largest common end is on the left: ");
            for (int i = 0; i < leftCount; i++)
                Console.WriteLine(arr1[i] + " ");
        }
        else
        {
            Console.WriteLine("The largest common end is on the right: ");
            for (int i = arr1.Length - rightCount; i < arr1.Length; i++)
                Console.WriteLine(arr1[i] + " ");
        }
    }
}