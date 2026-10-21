using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.EmployeeAnalytics
{
    internal class Employee
    {
        // Используем авто-свойства для всех данных
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; } // Для денег лучше использовать decimal, а не int
        public int Age { get; set; }
        public bool IsActive { get; set; }

        // Конструктор
        public Employee(string name, string department, decimal salary, int age, bool isActive)
        {
            Name = name;
            Department = department;
            Salary = salary;
            Age = age;
            IsActive = isActive;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Имя: {Name}, Отдел: {Department}, Зарплата: {Salary}, Возраст: {Age}, Активен: {IsActive}");
        }
    }
}