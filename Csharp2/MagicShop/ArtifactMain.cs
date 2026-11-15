using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.MagicShop.MagicShop
{
    internal class ArtifactMain
    {
        public static void ArtifactMain1()
        {
            MagicShoping shop = new MagicShoping();

            shop.AddArtifact(new Staff("Посох лоховской", 500, 41, "Легендарный", 100));
            shop.AddArtifact(new Amulet("Амулет крутой", 1000, 7, "Эпический", "Звезда"));
            shop.AddArtifact(new Staff("Посох крутой", 3200, 3217, "Эпический", 5100));
            shop.AddArtifact(new Staff("Посох сигмы", 155400, 75, "Редкий", 14200));
            shop.AddArtifact(new Amulet("Амулет отстойный", 10, 17, "Нищий", "Мусор"));

            shop.ShowInventory();

            shop.GetArtifactByCategory("Эпический");

            shop.GetMostPowerful();

            shop.GetTotalShopValue();

            shop.ShowItemsByCategory();

            shop.HasItemMoreExpensiveThan(100);

            shop.ShowTopChear(3);
        }
    }
}
