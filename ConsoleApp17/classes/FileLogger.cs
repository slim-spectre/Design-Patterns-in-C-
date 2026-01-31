namespace ConsoleApp17.classes;

public class FileLogger
{
    private static readonly Lazy<FileLogger> _instance =
        new Lazy<FileLogger>(() => new FileLogger());

    private FileLogger()
    {
        Console.WriteLine("Logger created");
    }

    public static FileLogger Instance => _instance.Value;

    public void Log(string message)
    {
        Console.WriteLine(message);
    }
}
