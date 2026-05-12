using System;

namespace CompanySystem
{
    /// <summary>
    /// Базовый класс для всех сотрудников.
    /// </summary>
    /// <remarks>
    /// Хранит базовую ставку и отработанные часы.
    /// Формула зарплаты: \f$ Salary = BaseRate \times Hours \f$
    /// </remarks>
    class Employee
    {
        private double baseRate;
        private double hours;

        public void Init(double rate, double hrs)
        {
            baseRate = rate;
            hours = hrs;
        }

        public virtual double CalculateSalary()
        {
            return baseRate * hours;
        }

        public void Display()
        {
            Console.WriteLine($"Ставка: {baseRate:F2} руб/ч, Часы: {hours:F2}");
            Console.WriteLine($"Зарплата: {CalculateSalary():F2} руб");
        }

        public double GetBaseRate() { return baseRate; }
        public double GetHours() { return hours; }
    }

    /// <summary>
    /// Менеджер (наследник Employee) с бонусом.
    /// </summary>
    /// <remarks>
    /// Зарплата менеджера увеличивается на 50% бонуса.
    /// </remarks>
    class Manager : Employee
    {
        private bool hasBonus;

        public void Init(double rate, double hrs, bool bonus)
        {
            base.Init(rate, hrs);
            hasBonus = bonus;
        }

        public override double CalculateSalary()
        {
            double salary = base.CalculateSalary();
            return hasBonus ? salary * 1.5 : salary;
        }
    }
}