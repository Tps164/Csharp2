using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.OrderHub
{
    internal class Order
    {
        public int Id { get; }
        public string ClientName { get; }
        public decimal ItemPrice { get; private set; }
        public decimal Weight { get; }
        public decimal DistanceKm { get; }
        public string Status { get; set; }
        private IDeliveryStrategy _deliveryStrategy; // поле хранит объект интерфэйса, _ - чтобы отличать поле класса от поля передамаемого в конструкторе

        public Order(int Id, string ClientName, decimal ItemPrice, decimal Weigth, decimal DistanceKm, string Status, IDeliveryStrategy deliveryStrategy)
        {
            if (ItemPrice <= 0 || Weigth <= 0)
            {
                throw new ArgumentException();
            }

            this.Id = Id;
            this.ClientName = ClientName;
            this.ItemPrice = ItemPrice;
            this.Weight = Weigth;
            this.DistanceKm = DistanceKm;

            this.Status = "Created";
            _deliveryStrategy = deliveryStrategy;
        }

        public void SetDeliveryStrategy(IDeliveryStrategy strategy)
        {
            _deliveryStrategy = strategy;
        }

        public decimal GetTotalCost()
        {
            return ItemPrice + _deliveryStrategy.CalculateCost(Weight, DistanceKm);
        }
    }
}
