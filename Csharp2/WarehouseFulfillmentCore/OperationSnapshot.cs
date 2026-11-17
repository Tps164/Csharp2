using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    // Снимок(Snapshot) — это объект, который фиксирует состояние системы в конкретный момент времени,
    // чтобы потом это состояние можно было откатить(сделать Undo).

    internal class OperationSnapshot
    {
        public Shipping Task { get; }        // Какую посылку взяли
        public int ExecutorId { get; }       // КАКОМУ ИМЕННО роботу её дали
        public decimal EnergySpent { get; }  // СКОЛЬКО ИМЕННО энергии с него списали

        public OperationSnapshot(Shipping task, int executorId, decimal energySpent)
        {
            Task = task;
            ExecutorId = executorId;
            EnergySpent = energySpent;
        }


        /*
        И каждый такой «чек» ты кладешь в стопку — Stack<OperationSnapshot> _history = new();:

           * Выполнил задачу 1 ➔ положил в стек снимок: (Посылка 1, Робот №1, 15 энергии).

           * Выполнил задачу 2 ➔ положил в стек снимок: (Посылка 2, Робот №2, 30 энергии).

           * Выполнил задачу 3 ➔ положил в стек снимок: (Посылка 3, Робот №3, 10 энергии).
        
         */

        /*
          Когда вызывается откат:

            1. _history.Pop() снимает самый верхний чек — там написано: «Задача 3 была у Робота №3, списали 10 энергии».
            Ты идешь в словарь _executors[snapshot.ExecutorId] и возвращаешь Роботу №3 его 10 энергии.

            2. Вызвали откат второй раз? _history.Pop() снимает следующий чек — там написано: «Задача 2 была у Робота №2, списали 30 энергии».
            Ты идешь к Роботу №2 и возвращаешь его 30 энергии.
         */
    }
}
