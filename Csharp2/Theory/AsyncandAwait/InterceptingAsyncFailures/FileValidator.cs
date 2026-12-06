namespace Csharp2.Theory.InterceptingAsyncFailures;

public class FileValidator
{
    public async Task ValidateFileAsync(string fileName, int delayMs)
    {   
        await Task.Delay(delayMs); // что это?

        if (string.IsNullOrEmpty(fileName)) 
            throw new ArgumentNullException("Имя файла не может быть пустым");
            
        if (fileName.EndsWith(".virus"))
            throw new InvalidOperationException("Обнаружен вредоносный файл");
    }
}