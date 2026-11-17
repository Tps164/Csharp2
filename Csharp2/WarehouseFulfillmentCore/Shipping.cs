using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal abstract class Shipping // че значит internal
    {
        public string Id { get; }
        public decimal MassСargo { get; }
        public int Distance { get; }
        public bool Fragility { get; }
        public string Status { get; set; }
        public decimal BaseCost { get; private set; }


        public Shipping(string id, decimal massCargo, int distance, bool fragility)
        {
            if (massCargo < 0 || distance < 0 || id == null || id == "")
            {
                throw new ArgumentException();
            }

            Id = id;
            MassСargo = massCargo;
            Distance = distance;
            Fragility = fragility;
            Status = "На проверке";
        }

        public virtual decimal CostCalculation() => MassСargo * Distance * 0.1m;
    }
}
