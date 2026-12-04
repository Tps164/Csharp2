// using Csharp2.WarehouseFulfillmentCore;
// using System;
// using System.Collections.Generic;
// using System.Text;

// /*
//  * is - проверка типа
//  * является ли объект экземпляром указанного класса?
//  * 
//  * as - (Безопасное приведение типа)
//  * пытается преобразовать объект к нужному типу
//  * 
//  * Если приведение возможно — возвращает объект приведенного типа
//    Если объект другого типа — НЕ падает с ошибкой, а возвращает null.
//  */


// namespace Csharp2.WarehouseFulfillmentCore
// {
//     internal class DispatchingKernel
//     {
//         Queue<Shipping> shippings = new();
//         Dictionary<int, Executor> executors = new(); // я ниразу не работал со словарем, зачем писать название вот так: _executors
//         Stack<OperationSnapshot> _history = new(); // я вроде даже никогда с ним не работал

//         public void FilteringDuplicates(Shipping shipping)
//         {
//             if (!shippings.Add(shipping.Id)) // Метод Add сам возвращает false, если такой Id уже есть в HashSet!
//             {
//                 // (O(1)) что это значит? и как я должен был догадаться что нужно использовать hashset?
//             }
//         }

//         public void IncomingBuffer(Shipping shipping)
//         {
//             shippings.Enqueue(shipping);
//         }

//         public void RegistryExecutor(Shipping shipping)
//         {
//             foreach(Executor el in executors)
//             {
//                 if(el.ExamAcceptShipping(shipping) == true)
//                 {
//                     executors[el.Id];
//                     el.TransportShipping(shipping);
//                 }

//             }
//         }

//         public void Archive(Shipping shipping)
//         {
//             archiveShippings.Push(shipping);
//         }

//         public void UndoShipping(Shipping shipping)
//         {
//             executor.CompensationShipping(shipping);

//             archiveShippings.Pop();
//             shippings.Enqueue(shipping);

//         }
//     }

//     // сделал программу очень примитивно( и то не верно) хд
// }