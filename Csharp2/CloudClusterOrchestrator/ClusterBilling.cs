using System;

namespace Csharp2.CloudClusterOrchestrator;

public class ClusterBilling
{
    // биллинг отвечает на три вопроса: что и сколько клиент потратил, какую сумму с него списать и прошла ли оплата

    public decimal TotalTrackedCost { get; private set; }

    public void BillngStart(VirtualMachine vm)
    {
        TotalTrackedCost += vm.CalculateActualHourlyRate(); // Считать нужно реальную стоимость с учетом типа сервера
        // поэтому складываем с методом подсчета
    }
}
