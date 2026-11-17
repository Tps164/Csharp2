using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal class UrgentShipping : Shipping
    {
        public UrgentShipping(string id, decimal massCargo, int distance, bool fragility) : base(id, massCargo, distance, fragility)
        {
        }

        public override decimal CostCalculation()
        {
            return BaseCost * 1.5m;
        }
    }
}
