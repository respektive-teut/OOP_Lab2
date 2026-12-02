using System;

namespace NumberTriangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введiть висоту: ");
            int height = int.Parse(Console.ReadLine());

            for (int i = 1; i <= height; i++)
            {
                for (int j = 0; j < height - i; j++)
                    Console.Write(" ");

                for (int j = 0; j < i; j++)
                    Console.Write(i + " ");

                Console.WriteLine();
            }
        }
    }
}
