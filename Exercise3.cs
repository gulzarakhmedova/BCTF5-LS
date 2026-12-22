using System;

namespace BCTF5_LS
{
    internal class Exercise3
    {
        public static void Run()
        {
            Random random = new Random();
            int secretNumber = random.Next(1, 101);

            int guess = 0;

            while (guess != secretNumber)
            {
                Console.WriteLine("Guess the number (1-100):");

                bool isValid = int.TryParse(Console.ReadLine(), out guess);

                if (!isValid)
                {
                    Console.WriteLine("Invalid input! Enter a number.");
                    continue;
                }

                if (guess < secretNumber)
                {
                    Console.WriteLine("Too low!");
                }
                else if (guess > secretNumber)
                {
                    Console.WriteLine("Too high!");
                }
                else
                {
                    Console.WriteLine("Correct! You guessed the number.");
                }
            }
        }
    }
}
