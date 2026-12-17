using System;

namespace BCTF5_LS
{
    internal class Exercise2
    {
        public static void Run()
        {
            Console.WriteLine("Enter the first number:");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the second number:");
            int num2 = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter the third number:");
            int num3 = int.Parse(Console.ReadLine());

            if (num1 > num2 && num1 > num3)
            {
                Console.WriteLine("The first number is the largest.");
            }
            else if (num2 > num1 && num2 > num3)
            {
                Console.WriteLine("The second number is the largest.");
            }
            else if (num3 > num1 && num3 > num2)
            {
                Console.WriteLine("The third number is the largest.");
            }
            else
            {
                Console.WriteLine("Some numbers are equal or all numbers are equal.");
            }
        }
    }
}
