using System;

namespace BCTF5_LS
{
    internal class Exercise2
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            int sum = 0;

            for (int i = 1; i <= number; i++)
            {
                if (i % 2 == 0)
                {
                    sum += i;
                }
            }

            Console.WriteLine("Sum of even numbers: " + sum);
        }
    }
}
