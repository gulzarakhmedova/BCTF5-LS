using System;

namespace BCTF5_LS
{
    internal class Exercise1
    {
        public static void Run()
        {
            Console.WriteLine("Enter a number:");
            int number = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} * {i} = {number * i}");
            }
        }
    }
}