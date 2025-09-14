using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter n: ");
        int n = int.Parse(Console.ReadLine());

        bool[] primes = new bool[n + 1];

        for (int i = 0; i <= n; i++)
            primes[i] = true;

        primes[0] = primes[1] = false;

        for (int p = 2; p <= n; p++)
        {
            if (primes[p])
            {
                Console.Write(p + " ");

                for (int mult = 2 * p; mult <= n; mult += p)
                    primes[mult] = false;
            }

        }
    }
}