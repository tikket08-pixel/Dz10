using System;
using System.Text;
using Tasks.Hobbies;
using Tasks.Students;

namespace Tasks
{
    internal static class Program
    {
        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Лабораторная работа 10. Задачи");
            Console.WriteLine(new string('=', 60));

            Task1Runner.Run();

            Console.WriteLine();
            Console.WriteLine(new string('=', 60));

            Task2Runner.Run();
        }
    }
}
