using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.WarehouseFulfillmentCore
{
    internal class DispatchingKernel
    {
        public Queue<Shipping> shippings = new();
        List<Executor> executors = new();
        Stack<Shipping> archiveShippings = new(); // я вроде даже никогда с ним не работал
        public int idExecutor = 0;

        private Executor executor;

        public void FilteringDuplicates(Shipping shipping)
        {
            if (shippings.Select(b => b.Id) == shipping.Id)
            {
                Console.WriteLine("Такой трек номер уже существует в реестре!");
            }
        }

        public void IncomingBuffer(Shipping shipping)
        {
            shippings.Enqueue(shipping);
        }

        public void RegistryExecutor(Shipping shipping)
        {
            foreach(var el in executors)
            {
                if(el.ExamAcceptShipping(shipping) == true)
                {
                    idExecutor = el.Id; // программа может работать токо одноврменно токо с одной операцией(
                    executor = el;
                    el.TransportShipping(shipping);
                }
                
            }
        }

        public void Archive(Shipping shipping)
        {
            archiveShippings.Push(shipping);
        }

        public void UndoShipping(Shipping shipping)
        {
            executor.CompensationShipping(shipping);

            archiveShippings.Pop(shipping);
            shippings.Enqueue(shipping);

        }
    }

    // сделал программу очень примитивно( и то не верно) хд
}
