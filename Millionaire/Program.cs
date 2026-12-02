using System;

namespace Millionaire
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] questions =
            {
                "Якi кольори має прапор України?",
                "У якому мiстi знаходиться ДТЕУ?",
                "Скiльки днiв має високосний рiк?",
                "Яка планета найближча до Сонця?",
                "Скiльки бiтiв в одному байтi?"
            };

            string[,] options =
            {
                {"Жовтий i блакитний", "Червоний i зелений",
                 "Чорний i жовтий", "Зелений i фiолетовий"},
                {"Вiнниця", "Київ", "Львiв", "Одеса"},
                {"365", "364", "366", "360"},
                {"Марс", "Земля", "Венера", "Меркурiй"},
                {"8", "4", "16", "32"}
            };

            int[] correct = { 1, 2, 3, 4, 1 };
            int score = 0;

            for (int i = 0; i < questions.Length; i++)
            {
                Console.WriteLine("Поточнi бали: " + score);
                Console.WriteLine(questions[i]);

                for (int j = 0; j < 4; j++)
                    Console.WriteLine((j + 1) + ". " + options[i, j]);

                Console.Write("Ваша вiдповiдь: ");
                string answer = Console.ReadLine();

                if (answer != correct[i].ToString())
                {
                    Console.WriteLine("Неправильна вiдповiдь!");
                    break;
                }

                score += 100;
                Console.WriteLine("Правильна вiдповiдь!");
                Console.WriteLine();
            }

            Console.WriteLine("Пiдсумковi бали: " + score);
        }
    }
}
