using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal class BalancingAndRouting
    {
        public void Distribution(Queue<Shipping> shippings, List<Executor> executors, Func<Shipping, Shipping> filter) // правило принимаем складские операции нескольких типов (shipping - родитель всех типов операций)
        { // я хз как сделать правило, чтобы чел из вне мог сразу поставить любой параметр какой токо захотел по операции, будь это тип, или заряд исполнителя..
            var shipping = shippings.Dequeue();

            foreach (var el in executors) {
                if(el.Select(filter) && el.ChargeLevel > 40 && el.MaxLoadCapacity > shipping.MassСargo)
                {

                }




            }
        }
    }
}
