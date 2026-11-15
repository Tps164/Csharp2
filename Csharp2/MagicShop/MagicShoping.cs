using Csharp2.MagicShop.MagicShop;
using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop
{
    internal class MagicShoping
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

        public void ShowItemsByCategory()
        {
            var groups = inventory.GroupBy(x => x.GetRarity());

            foreach(var group in groups)
            {
                Console.WriteLine($"Редкость: {group.Key}");
                foreach(var item in group)
                {
                    item.ShowInfo();
                }
            }
        }

        public bool HasItemMoreExpensiveThan(decimal targetPrice)
        {
            return inventory.Any(x => x.GetPrice() > targetPrice);

        }

        public void ShowTopChear(int count)
        {
            var cheapItems = inventory.OrderBy(x => x.GetPrice()).Take(count);

            Console.WriteLine($"Топ {count} самых дешевых товаров: ");
            foreach(var item in cheapItems)
            {
                item.ShowInfo();
            }
        }

        
    }
}
