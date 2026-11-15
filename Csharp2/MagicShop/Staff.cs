using Csharp2.MagicShop.MagicShop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop
{
    internal class Staff : Artifact
    {
        private int manaBonus;

        public Staff(string name, decimal price, int power, string rarity, int manaBonus) : base(name, price, power, rarity)
        {
            this.manaBonus = manaBonus;
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Mana Bonus: {manaBonus}");
        }
    }
}
