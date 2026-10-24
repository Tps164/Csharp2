using System;
using System.Collections.Generic;
using System.Text;

/*
 * ПЛОХОЙ ПРИМЕР:
 *  Нарушение паттерна SOLID
 */


namespace Csharp2.Theory.Strategy
{
    enum GunType
    {
        WaterGun,
        Plunger,
        Broom
    }

    internal class BadPrimer
    {
        public String Name = "Сквидвард";
        
        public void Attack(GunType gunType) {
            Console.WriteLine($"{Name} грозно стоит");
        
            switch(gunType) {
                case GunType.WaterGun:
                    Console.WriteLine($"{Name} нападает водяным пистолетом");
                    break;
                
                case GunType.Plunger:
                    Console.WriteLine($"{Name} нападает вантузом");
                    break;
                
                case GunType.Broom:
                    Console.WriteLine($"{Name} нападает веником");
                    break;
                
            }

            Console.WriteLine($"{Name} перестрает грозно стоять");


    }
}
