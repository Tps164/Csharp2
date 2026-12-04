using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.EmployeeAnalytics
{
    internal class GameEngine
    {
        List<Employee> employees = new List<Employee>(); // динамический - который безграниц(сам увеличивается?)

        public void AverageEmployee()
        {
            var averageEmployee = employees
                .Where(x => x.IsActive == true && x.Salary > 70000)
                .OrderBy(x => x.Age);

            Console.WriteLine("Выборка активных сотрудников с зарплатой более 70к: \n");
            foreach (var i in averageEmployee)
            {
                i.ShowInfo();
            }
        }

        public void UniqueDepartments()
        {
            var uniqueDepartments = employees
                .Select(x => x.Department)
                .Distinct()
                .OrderBy(x => x)  // сортируй саму эту строку по ее значению
                .ToList();

            Console.WriteLine("Список всех уникальных названий отделов: \n");
            foreach (var i in uniqueDepartments)
            {
                Console.WriteLine(i);
            }
        }

        public void GroupingByDepartments()
        {
            var groups = employees.GroupBy(x => x.Department);

            foreach (var group in groups)
            {
                Console.WriteLine($"Отдел: {group.Key}");
                Console.WriteLine($"Колво сотрудников: {group.Count()}");
                Console.WriteLine($"Средняя зарплата: {group.Average(x => x.Salary)}");
                Console.WriteLine();
            }
        }

        public void fdsf()
        {
            var hasYoung = employees.Any(x => x.Age < 21);
            var hrAllRich = employees.Where(x => x.Department == "HR").All(x => x.Salary > 30000);

            Console.WriteLine($"Есть ли сотрудники младше 21: {hasYoung}");
            Console.WriteLine($"У всех ли в HR зарплата >30к {hrAllRich}");
        }

        public void Top3HighestPaidEmployees()
        {
            var topEmployees = employees
                .Where(x => x.IsActive && x.Age > 25)       // 1. Только работающие и старше 25
                .OrderByDescending(x => x.Salary)          // 2. Сортируем по зарплате (от большего к меньшему)
                .Take(3)                                   // 3. Берем ровно топ-3
                .ToList();                                 // 4. Упаковываем в реальный список

            Console.WriteLine("--- Топ-3 самых высокооплачиваемых сотрудника (старше 25) ---");
            foreach (var emp in topEmployees)
            {
                emp.ShowInfo(); // Выводим каждого топ-сотрудника
            }
        }


    }
}
