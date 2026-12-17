using System;
using System.Text;

namespace BCTF5_LS
{
    internal class Exercise1
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Enter your age:");
            int age = int.Parse(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("გილოცავ! ხმის მიცემის უფლება გაქვთ.");
            }
            else
            {
                Console.WriteLine("სამწუხაროდ ხმის მიცემის უფლება ჯერ არ გაქვთ.");
            }
        }
    }
}