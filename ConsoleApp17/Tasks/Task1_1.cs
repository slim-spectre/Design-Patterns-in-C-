using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task1_1
{
    public static void Run()
    {
        var gov = Government.GetInstance("Ukraine", 100);
        var sameGov = Government.GetInstance();
        Console.WriteLine(sameGov.Name);
    }
}