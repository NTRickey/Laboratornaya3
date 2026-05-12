using System;

namespace CompanySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УЧЕТА СОТРУДНИКОВ ===\n");

            Employee ivan = new Employee();
            ivan.Init(500, 160); // 500 руб/ч, 160 часов

            Employee petr = new Employee();
            petr.Init(700, 140);

            Manager svetlana = new Manager();
            svetlana.Init(800, 150, true); // с бонусом

            Department it = new Department();
            it.Init("IT-отдел", ivan, petr, svetlana, 160, 140, 150, 50000);

            it.Display();

            Employee best = it.GetBestEmployee();
            Console.WriteLine("\n--- Лучший сотрудник отдела ---");
            best.Display();

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}