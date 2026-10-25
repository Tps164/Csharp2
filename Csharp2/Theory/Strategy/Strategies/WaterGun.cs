using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.Theory.Strategy.Strategies
{
    internal class WaterGun : IWeapon
    {
        public void Shoot()
        {
            Console.WriteLine("attacks with a water gun");
        }
    }
}
