using System;

namespace Csharp2.Theory.AsyncandAwait.ReportGeneratorCancellation;

public class ProgramMainGeneretor
{

    public static async Task MainGenerator()
    {
        // мне кажеться я фундументально ниче не понял

        // кто является этим самым челом который запустил задачу?

        // Эскперемент 1
        ReportGenerator reportGenerator = new ReportGenerator();

        using var cts = new CancellationTokenSource(); // using - защита от утечек в памяти

        var pages = await reportGenerator.GeneratorReportAsync(3, cts.Token); // что такое второе?

        System.Console.WriteLine($"[Успех] отсчет сформирован. Обработано страниц: {pages}");

        // Эксперемент 2

        using var ctsTimeout = new CancellationTokenSource(TimeSpan.FromSeconds(1.2)); // TimeSpan - тип для обозначения продолжительности времени,в 1с 200мс

        try
        {
            var pageserr = await reportGenerator.GeneratorReportAsync(10, ctsTimeout.Token);
        }
        catch (OperationCanceledException)
        {
            System.Console.WriteLine("[Отмена] формирование отчета отменено по таймауту!");
        }
    }
}
