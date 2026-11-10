using System;
using System.Collections.Generic;
using System.Text;

namespace Csharp2.SmartClimateControl
{
    internal class Program
    {

        public static void ProgramMain2()
        {

            ClimateHub climateHub = new ClimateHub();
            EmergencyNotificationService emergencyNotificationService = new EmergencyNotificationService();

            climateHub.AlertTriggered += emergencyNotificationService.EventHandler; // Она регистрирует метод EventHandler в списке рассылки AlertTriggered

            // когда данные в норме, сработает этот вывод в консоль
            climateHub.NormalMetricsReceived += data => Console.WriteLine($"[ОК] Показания в {data.RoomName} стабильны."); // принимает data, и печатает ее в консоль. И сразу привязали к событию NormalMetricsReceived.

            var r1 = new ClimateData("Серверная", 42.5, 30, 450);
            var r2 = new ClimateData("Гостинная", 22.0, 45, 600);
            var r3 = new ClimateData("Кухня", 25.0, 85, 1400);
            var r4 = new ClimateData("Спальня", 21.0, 50, 800);
            

            climateHub.RecordMetrics(r1);
            climateHub.RecordMetrics(r2);
            climateHub.RecordMetrics(r3);
            climateHub.RecordMetrics(r4);


            climateHub.Analyze(r1, b => b.Temperature >= 35.0 || b.Co2Level >= 1000, "Опасно, температура выше 35.0 ИЛИ уровень CO₂ превышает 1000.");
            climateHub.Analyze(r2, b => b.Temperature >= 35.0 || b.Co2Level >= 1000, "Опасно, температура выше 35.0 ИЛИ уровень CO₂ превышает 1000.");
            climateHub.Analyze(r3, b => b.Temperature >= 35.0 || b.Co2Level >= 1000, "Опасно, температура выше 35.0 ИЛИ уровень CO₂ превышает 1000.");
            climateHub.Analyze(r4, b => b.Temperature >= 35.0 || b.Co2Level >= 1000, "Опасно, температура выше 35.0 ИЛИ уровень CO₂ превышает 1000.");

            var humidRooms = climateHub.QueryMetrics(b => b.Humidity >= 40); // метод возвратит список
            Console.WriteLine("\nКомнаты с влажностью >= 40%");
            foreach (var room in humidRooms)
            {
                Console.WriteLine($"Комната: {room.RoomName}, Влажность: {room.Humidity}%");
            }

            Console.WriteLine($"Средняя температура: {climateHub.ComputeAverage(b => b.Co2Level <= 900, b => b.Temperature):F1}°C");
            
            Console.WriteLine($"Всего тревог: {emergencyNotificationService.AlarmCount}");
        }
    }
}
