using System;

namespace CountNumberOccurrences
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 3, 4, 4, 2, 3, 3, 4, 3, 2 };

            int[] counts = new int[1001];

            foreach (int number in numbers)
            {
                counts[number]++;
            }

            Console.WriteLine("Number occurrences:");

            for (int i = 0; i < counts.Length; i++)
            {
                if (counts[i] > 0)
                {
                    Console.WriteLine($"{i}: {counts[i]} times");
                }
            }
        }
    }
}