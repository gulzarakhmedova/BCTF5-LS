using System;

namespace BCTF5_LS
{
    internal class Exercise3
    {
        public static void Run()
        {
            Console.WriteLine("Enter the first number:");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second number:");
            int num2 = int.Parse(Console.ReadLine());

            int sum = num1 + num2;

            if (num1 == num2)
            {
                sum = sum * 3;
            }

            Console.WriteLine(sum);
        }
    }
}