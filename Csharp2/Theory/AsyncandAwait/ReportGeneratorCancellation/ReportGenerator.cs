using System;
using System.Threading;
using System.Threading.Tasks;

namespace Csharp2.Theory.AsyncandAwait.ReportGeneratorCancellation;

public class ReportGenerator
{
    public async Task<int> GeneratorReportAsync(int totalPages, CancellationToken cancellationToken)
    {
        if (totalPages <= 0)
        {
            throw new ArgumentException("Количество страниц должно быть больше нуля.", nameof(totalPages));
        }

        for (int i = 1; i <= totalPages; i++)
        {
            // Передаем токен в задержку — если сработает отмена, Task.Delay мгновенно выбросит OperationCanceledException
            await Task.Delay(500, cancellationToken);

            // Дополнительная страховка: проверка флага отмены
            cancellationToken.ThrowIfCancellationRequested();
        }

        return totalPages;
    }
}