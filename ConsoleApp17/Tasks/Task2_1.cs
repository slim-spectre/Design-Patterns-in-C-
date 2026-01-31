using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task2_1
{
    public static void Run()
    {
        Task[] tasks = new Task[5];

        for (int i = 0; i < 5; i++)
        {
            tasks[i] = Task.Run(() =>
            {
                var logger = FileLogger.Instance;
                logger.Log("Hello from task");
            });
        }

        Task.WaitAll(tasks);
    }
}