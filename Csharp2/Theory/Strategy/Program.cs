// добавили namespase которые ему потребуются
using Csharp2;
using Csharp2.Theory.Strategy;
using Csharp2.Theory.Strategy.Strategies;

using System;
using System.Collections.Generic;
using System.Text;

Hero hero = new("Squidward");

hero.Attack();

hero.SetWeapon(new Broom());

hero.Attack();

hero.SetWeapon(new Plunger());

hero.Attack();

Console.ReadLine();

namespace Csharp2.Theory.Strategy
{
    internal class Program
    {
        

    }
}
