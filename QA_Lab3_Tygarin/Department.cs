using System;

namespace CompanySystem
{
    /// <summary>
    /// Класс, представляющий отдел компании.
    /// </summary>
    class Department
    {
        private string name;
        private Employee emp1, emp2, emp3;
        private int hours1, hours2, hours3;
        private double extraBonus;

        public void Init(string n, Employee e1, Employee e2, Employee e3, int h1, int h2, int h3, double bonus)
        {
            name = n;
            emp1 = e1; emp2 = e2; emp3 = e3;
            hours1 = h1; hours2 = h2; hours3 = h3;
            extraBonus = bonus;
        }

        public double TotalSalary()
        {
            return extraBonus +
                   emp1.CalculateSalary() * hours1 +
                   emp2.CalculateSalary() * hours2 +
                   emp3.CalculateSalary() * hours3;
        }

        public void Display()
        {
            Console.WriteLine($"\n=== ОТДЕЛ: {name} ===");
            Console.WriteLine("Сотрудник 1:"); emp1.Display();
            Console.WriteLine($"Часы (факт): {hours1}");
            Console.WriteLine("Сотрудник 2:"); emp2.Display();
            Console.WriteLine($"Часы (факт): {hours2}");
            Console.WriteLine("Сотрудник 3:"); emp3.Display();
            Console.WriteLine($"Часы (факт): {hours3}");
            Console.WriteLine($"\nПремия отдела: {extraBonus:F2} руб");
            Console.WriteLine($"Общий ФОТ: {TotalSalary():F2} руб");
        }

        public Employee GetBestEmployee()
        {
            double s1 = emp1.CalculateSalary() * hours1;
            double s2 = emp2.CalculateSalary() * hours2;
            double s3 = emp3.CalculateSalary() * hours3;

            if (s1 >= s2 && s1 >= s3) return emp1;
            else if (s2 >= s1 && s2 >= s3) return emp2;
            else return emp3;
        }
    }
}