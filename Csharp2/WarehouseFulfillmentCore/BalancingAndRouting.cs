// using System;
// using System.Collections.Generic;
// using System.Text;

// namespace Csharp2.WarehouseFulfillmentCore
// {
//     internal class BalancingAndRouting
//     {
//         public void Distribution(Queue<Shipping> shippings, List<Executor> executors, Func<Executor, Shipping, bool> suitabilityRule) // правило принимаем складские операции нескольких типов (shipping - родитель всех типов операций)
//         { // "Опасный груз давать только роботам с грузоподъемностью > 500": (executor, shipping) => !(shipping is DangerousShipping) || executor.MaxLoadCapacity > 500;

//             var shipping = shippings.Dequeue();

//             foreach (var el in executors) {
//                 if(suitabilityRule(executor, shipping) && el.ChargeLevel > 40 && el.MaxLoadCapacity > shipping.MassСargo)
//                 {

//                 }




//             }
//         }
//     }
// }
