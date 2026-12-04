using System;

namespace Csharp2.CloudClusterOrchestrator;

public class MonitoringService
{

    // можно подисаться на событие на имея метода
    // Создавать отдельный класс или метод необязательно, если логика реакции занимает 1–2 строки.
    // cloudCluster.ServerStarted += vm => 
    // Console.WriteLine($"[MONITORING] Сервер {vm.HostName} запущен.");    


    public void MonitorRun(VirtualMachine vm)
    {
        System.Console.WriteLine($"[MONITORING] Сервер {vm.HostName} (ID: {vm.Id}) успешно запущен. Почасовая стоимость: {vm.CalculateActualHourlyRate()} руб.");
    }

    public void MonitorFailed(VirtualMachine vm, string msg)
    {
        System.Console.WriteLine($"[ALERT] Отказ в запуске {vm.HostName}. Причина: {msg}.");
    }
}
