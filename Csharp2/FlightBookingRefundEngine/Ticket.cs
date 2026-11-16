using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.FlightBookingRefundEngine
{
    internal class Ticket
    {
        public int Id { get; }
        public string PassengerName { get; }
        public string FlightNumber { get; }
        public decimal BasePrice { get; private set; }
        public decimal PassengerBalance { get; set; }
        public string StatusTicket { get; set; }
        public int HoursUntilFlight { get; }

        public Ticket(int id, string passengerName, string flightNumber, decimal basePrice, decimal passengerBalance, int hoursUntilFlight)
        {
            if (passengerBalance < 0 || basePrice < 0) throw new ArgumentException();
            Id = id;
            PassengerName = passengerName;
            FlightNumber = flightNumber;
            BasePrice = basePrice;
            PassengerBalance = passengerBalance;
            StatusTicket = "На проверке";
            HoursUntilFlight = hoursUntilFlight;
        }
    }
}
