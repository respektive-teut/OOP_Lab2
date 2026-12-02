using System;

namespace LeapYear
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введiть рiк: ");
            int year = int.Parse(Console.ReadLine());

            if (year % 400 == 0 ||
                (year % 4 == 0 && year % 100 != 0))
                Console.WriteLine("Рiк високосний.");
            else
                Console.WriteLine("Рiк не високосний.");
        }
    }
}
