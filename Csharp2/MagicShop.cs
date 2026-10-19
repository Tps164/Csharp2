using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2
{
    internal class MagicShop
    {
        public List<Artifact> inventory = new List<Artifact>();

       
        public void AddArtifact(Artifact artifact)
        {
            inventory.Add(artifact);
        }

        public void ShowInventory()
        {
            foreach (var artifact in inventory)
            {
                artifact.ShowInfo();
            }
        }

        public void GetArtifactByCategory(string rarity)
        {
            var j = inventory.Where(x => x.GetRarity() == rarity).ToList();
            
            Console.WriteLine("По редкости: \n");
            foreach(var i in j)
            {
                i.ShowInfo();
            } 
        }

        public void GetMostPowerful()
        {
            var j = inventory.OrderByDescending(x => x.GetPower()).FirstOrDefault();

            if(j != null)
            {
                Console.WriteLine($"Самый мощный артефакт в магазине: \n");
                j.ShowInfo();
            }
        }

        public void GetTotalShopValue()
        {
            var sum = inventory.Sum(x => x.GetPrice());
            Console.WriteLine($"Общая стоимость всех товаров на складе: {sum}");
        }
        
    }
}
