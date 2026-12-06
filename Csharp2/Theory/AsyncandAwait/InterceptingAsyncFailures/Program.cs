namespace Csharp2.Theory.InterceptingAsyncFailures;

public class Program
{
    public async static Task ProgramFileMain()
    {
        FileValidator _fileValidator = new FileValidator();
        var task1 = _fileValidator.ValidateFileAsync("system.virus", 1000);
        var task2 = _fileValidator.ValidateFileAsync("", 500);
        var task3 = _fileValidator.ValidateFileAsync("readme.txt", 1500);

        var allTasks = Task.WhenAll(task1, task2, task3);

        try
        {
            await allTasks;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ex: {ex}");
            if (allTasks.Exception != null)
            {
                foreach (var el in allTasks.Exception.InnerExceptions) 
                    Console.WriteLine($"ошибки: {el}");
            }
        }
    }
}