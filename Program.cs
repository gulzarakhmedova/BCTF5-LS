namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an integer:");
            int number = int.Parse(Console.ReadLine());


            Console.WriteLine("Is Even: " + IsEven(number));
            Console.WriteLine("Is Prime: " + IsPrime(number));
            Console.WriteLine("Count Digits: " + CountDigits(number));
            Console.WriteLine("Reverse Number: " + ReverseNumber(number));


            bool IsPositive(int num)
            {
                return num > 0;
            }

            Console.WriteLine("Is Positive: " + IsPositive(number));
        }


        static bool IsEven(int number)
        {
            return number % 2 == 0;
        }


        static bool IsPrime(int number)
        {
            if (number <= 1)
                return false;

            for (int i = 2; i < number; i++)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }


        static int CountDigits(int number)
        {
            long num = number;

            if (num < 0)
                num = -num;

            if (num == 0)
                return 1;

            int count = 0;

            while (num > 0)
            {
                num = num / 10;
                count++;
            }

            return count;
        }


        static long ReverseNumber(int number)
        {
            long num = number;
            int sign = 1;

            if (num < 0)
            {
                sign = -1;
                num = -num;
            }

            long reversed = 0;

            while (num > 0)
            {
                long digit = num % 10;
                reversed = reversed * 10 + digit;
                num = num / 10;
            }

            return reversed * sign;
        }
    }
}