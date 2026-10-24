using Csharp2.Theory.Strategy.Strategies;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy
{
    // Паттерн Стратегия - вынос изменяемого поведения в отдельные классы

    // че такое _
    internal class Hero
    {
        private readonly string _name; // че это
        private IWeapon? _weapon;
    
        public Hero(string name)
        {
            _name = name;
        }

        public void SetWeapon(IWeapon weapon)
        {
            _weapon = weapon;
        }

        public void Attack()
        {
            Console.WriteLine(">>>");

            if(_weapon is null)
            {
                Console.WriteLine($"{_name} can`t attack. Set a weapon.");
                return;
            }

            Console.WriteLine($"{_name} stands menacingly");

            Console.Write($"{_name} ");

            _weapon.Shoot();

            Console.WriteLine($"{_name} ceases to stand menacingly");

        }
    }
}
