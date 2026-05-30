using System;

namespace PracticalWork1
{
    class Task3_Filter
    {
        delegate bool FilterPredicate(int number);

        static void FilterArray(int[] numbers, FilterPredicate predicate)
        {
            foreach (int num in numbers)
            {
                if (predicate(num))
                {
                    Console.Write(num + " ");
                }
            }
            Console.WriteLine();
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 3:");

            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            FilterArray(numbers, x => x % 2 == 0);
            FilterArray(numbers, x => x > 5);
            FilterArray(numbers, x => x % 2 != 0);
        }
    }
}