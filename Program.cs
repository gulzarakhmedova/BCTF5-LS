namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = { 3, 5, -4, 8, 11, 1, -1, 6 };

            Console.WriteLine("Enter target sum:");
            int targetSum = int.Parse(Console.ReadLine());

            int[][] resultArray = new int[0][];

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[i] + array[j] == targetSum)
                    {
                        Array.Resize(ref resultArray, resultArray.Length + 1);

                        resultArray[resultArray.Length - 1] =
                        new int[] { array[i], array[j] };
                    }
                }
            }

            if (resultArray.Length == 0)
            {
                Console.WriteLine("No pairs found.");
            }
            else
            {
                foreach (int[] pair in resultArray)
                {
                    Console.Write("[");

                    for (int i = 0; i < pair.Length; i++)
                    {
                        Console.Write(pair[i]);

                        if (i < pair.Length - 1)
                        {
                            Console.Write(", ");
                        }
                    }

                    Console.WriteLine("]");
                }
            }
        }
    }
}
