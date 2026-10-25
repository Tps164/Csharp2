using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy.Strategies
{
    internal class Plunger : IWeapon
    {
        public void Shoot()
        {
            Console.WriteLine("attack with a plunger");
        }
    }
}
