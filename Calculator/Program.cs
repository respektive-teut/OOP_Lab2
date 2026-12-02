using System;
using System.Data;

namespace Calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введiть вираз: ");
            string expression = Console.ReadLine();

            try
            {
                DataTable table = new DataTable();
                object result = table.Compute(expression, null);
                Console.WriteLine("Результат: " + result);
            }
            catch
            {
                Console.WriteLine("Некоректний вираз.");
            }
        }
    }
}
