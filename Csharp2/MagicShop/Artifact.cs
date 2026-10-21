using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal abstract class Artifact
    {
        private string Name { get; set; }
        private decimal price { get; set; }
        private int power;
        private string rarity;
        

        public Artifact(string name, decimal price, int power, string rarity)
        {
            Name = name;
            this.price = price;
            this.power = power;
            this.rarity = rarity;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Name: {Name}, Price: {price}, Power: {power}, Rarity: {rarity}");
        }

        public string GetRarity()
        {
            return this.rarity;
        }

        public int GetPower()
        {
            return this.power;
        }

        public decimal GetPrice()
        {
            return this.price;
        }

    }
}
