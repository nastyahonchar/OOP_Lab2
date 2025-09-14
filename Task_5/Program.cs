using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter first array: ");
        char[] arr1 = Console.ReadLine().Replace(" ", "").ToCharArray();
        Console.WriteLine("Enter second array: ");
        char[] arr2 = Console.ReadLine().Replace(" ", "").ToCharArray();

        int minLength = Math.Min(arr1.Length, arr2.Length);
        bool firstIsSmaller = false;
        bool equal = true;

        for (int i = 0; i < minLength; i++)
        {
            if (arr1[i] < arr2[i])
            {
                firstIsSmaller = true;
                equal = false;
                break;
            }
            else if (arr1[i] > arr2[i])
            {
                firstIsSmaller = false;
                equal = false;
                break;
            }
        }

        if (equal)
        {
            firstIsSmaller = arr1.Length <= arr2.Length;
        }

        if (firstIsSmaller)
        {
            Console.WriteLine(new string(arr1));
            Console.WriteLine(new string(arr2));
        }
        else
        {
            Console.WriteLine(new string(arr2));
            Console.WriteLine(new string(arr1));

        }
    }
}