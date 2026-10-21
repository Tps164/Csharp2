using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal class Amulet : Artifact
    {
        private string element;

        public Amulet(string name, decimal price, int power, string rarity, string element) : base(name, price, power, rarity)
        {
            this.element = element;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Element: {element}");
        }
    }
}
