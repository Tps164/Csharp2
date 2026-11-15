//using Csharp2.EmployeeAnalytics;
//using System;
//using System.Collections.Generic;
//using System.Text;

//namespace Csharp2.Theory.DelegatesAndEvents
//{
//    internal class delegates
//    {
//        /*
//        Делегаты - это ссылки на методы
//        Есть два вида делегатов:
//        1. Singlecast - ссылается на один метод
//        2. Multicast - ссылается на несколько методов одновременно(с одинаковой сингатурой)
        
//        Если наш код не может быть исполнен без вызова внешнего кода, то нужно выбрать делигат. Че это значит?
        
//        */

//        // не понял зачем нужны делигаты и где их применять


//        public delegate void NoParameters();

//        public delegate string WithParameters(string name1, string name2);

//        static void Main()
//        {
//            // без параметров
//            NoParameters noPrm = new(ShowMassage1); // Singlecast

//            noPrm += ShowMassage3; // Multicast // можем прибавлять и удалять методы

//            noPrm(); // вызов

//            Console.ReadLine();

//            // с параметрами
//            WithParameters withPrm = new(ShowMassage2);

//            string value = withPrm("Boris", "Ivan");

//            Console.WriteLine(value);

//            Console.ReadLine();

//            // с анонимной функцией
//            NoParameters noPrm2 = delegate ()
//            { // чтобы не выносить логику в отд метод, можно сделать так
//                Console.WriteLine($"Have fun!");
//            };

//            // noPrm2();

//            Test(noPrm2);

//            Console.ReadLine();
//        }

//        private static void Test(NoParameters noPrm)
//        { // можно просить делегат в параметрах(т.к. это тип данных)
//            noPrm2();
//        }

//        private static void ShowMassage1()
//        {
//            Console.WriteLine("Have fun!");
//        }

//        private static void ShowMassage3() => Console.WriteLine($"See you!");

//        private static string ShowMassage2(string name1, string name2)
//        {
//            Console.WriteLine($"{name1}, {name2} Have fun!");

//            return "hey sigma";
//        }



//        // классный пример (я тож его плохо понял)

//        // ДЕЛИГАТ

//        enum Position
//        { // перечесление с должностями компании
//            Manager,
//            VicePresident
//        }

//        class Employee
//        { // класс сотрудники с свойствами должности и бонусом(скоко денег получит сотр в конце года)
//            public Position Position { get; set; }

//            public int Bonus { get; set; }
//        }

//        public delegate int CalculateBonus(Position position);
//        // делегат, который хранит ссылку на метод(который принимает позицию сотрудника,
//        // и высчитывает годовой бонус(int)).
//        // У каждого сотрудника в зависимости от должности будет разный годовой бонус

//        public CalculateBonus CalculateBonusForEmployee { get; set; } // свойство с типом нашего делегета, ждем от внешнего кода, метод с заданной сигнатурой

//        private void CalculateBonus(IEnumerable<Employee> employees)
//        {
//            foreach (var item in employees)
//            {
//                employees.Bonus = CalculateBonusForEmployee(employee.Position); // расчитываем бонус для каждого сотрудника
//            }
//        }

//        // просим код из вне, помочь нам с расчетом бонуса(без это помощи наш метод не сможет обойтись)


//        // СОБЫТИЕ

//        class Employee
//        {
//            public int Id { get; set; }
//        }

//        public delegate void Congratulate(int employeeId); // делигат

//        public event Congratulate Congratulated; // событие

//        public void CongratulateEmployees(Ienumerable<Employee> employees)
//        {
//            foreach (Employee employee in employees)
//            {
//                // ... код бизнес логики... (начисление премии, рассылка, выдача путевок) (все что необходимо сделать, делаем сами. Помощь из вне не нужна)

//                // оповещение
//                Congratulated(employee.Id); // оповещяем через событие всех, что сотрудник с Id, поздравлен 
//            }
//        }

//        // Не зависим от внешней логики. В таких случаеях уместно событие а не делигат
//    }
//}

///*
//Событие: нет возвращаемого значения
//        вызов может сделан токо из внутри класса где объявлено событие(снаруже нельзя)
//        событие может быть объявлено на уровне интерфэйса

//Делигат: есть возвращаемое значение
//        возможен вызов извне
//        нельзя исп в интерфэйсах
//        могут быть переданы в параметрах метода

//ЕСЛИ НЕ ПОНЯТНО ЧТО БРАТЬ, БЕРИ СОБЫТИЕ
//*/

///*
//public delegate void Congratulate(int employeeId);
//public interface IMeneger
//{
//    event Congratulate Congratulated;
//}
//*/