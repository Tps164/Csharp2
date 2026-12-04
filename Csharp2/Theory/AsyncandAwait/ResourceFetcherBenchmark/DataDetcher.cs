namespace Csharp2.Theory.AsyncandAwait.ResourceFetcherBenchmark;

// сервисный класс, имитирующий получение данных из сети
public class DataDetcher 
{
    public async Task<int> FetchDataAsync(string resourseName, int delayMs, int bytesCount)
    {
        if (resourseName == null || delayMs <= 0 || bytesCount < 0) throw new ArgumentException(); // && - и, || - или
        await Task.Delay(delayMs);
        return bytesCount;
    }
}