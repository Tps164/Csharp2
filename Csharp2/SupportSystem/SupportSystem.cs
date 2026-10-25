using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading.Channels;

namespace Csharp2.SupportSystem
{
    internal class SupportSystem
    {
        // HashSet
        public HashSet<string> ipAdreses = new HashSet<string>();

        //Queue
        public Queue<string> tickets = new Queue<string>();

        //Dictionary
        Dictionary<int, string> idEmployees = new Dictionary<int, string>(); // int - ID сотрудника поддержки, string - его имя

        public void addHashSet()
        {
            ipAdreses.Add("192.168.1.1");
            ipAdreses.Add("10.0.0.5");
            ipAdreses.Add("192.168.1.1");

            foreach(var el in ipAdreses)
            {
                Console.WriteLine(el);
            }
        }

        public void addTikets()
        {
            tickets.Enqueue("Проблема с входом");
            tickets.Enqueue("Ошибка оплаты");
            tickets.Enqueue("Забыл пароль");
   
        }

        public void removeTickets()
        {
            while (tickets.Count > 0)
            {
                
                string ticket = tickets.Dequeue(); // достали и сразу удалили из начала очереди
                Console.WriteLine($"Оператор обрабатывает запрос: {ticket}");
            }
        }

        public void addEmployees()
        {
            idEmployees.Add(1, "Алексей");
            idEmployees.Add(2, "Ольга");
        }

        public void searchEmployees(int item)
        {
            if (idEmployees.ContainsKey(item)) // есть ли у нас ключ item в книге? (true/false)
                Console.WriteLine($"Найден новый сотрудник: {idEmployees[item]}");
            else
                Console.WriteLine("Сотрудник с таким ID не найден.");
        }

    }
}
