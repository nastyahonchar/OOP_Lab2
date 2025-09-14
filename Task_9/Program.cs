using System;

class Program
{
    static void Main()
    {
        char[] alphabet = new char[26];
        for (int i = 0; i < 26; i++)
        {
            alphabet[i] = (char)('a' + i);
        }

        Console.WriteLine("Enter a word: ");
        string word = Console.ReadLine();

        for (int i = 0; i < word.Length; i++)
        {
            char ch = word[i];
            int index = 0;

            for (int j = 0; j < alphabet.Length; j++)
            {
                if (alphabet[j] == ch)
                {
                    index = j;
                    break;
                }
            }

            Console.WriteLine(ch + " -> " + index);
        }
    }
}