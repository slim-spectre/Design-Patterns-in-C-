using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task2_3
{
    public static void Run()
    {
        var dev1 = new Developer
        {
            Name = "Alex",
            ProjectDetails = new ProjectDetails
            {
                ProjectName = "AI System",
                DurationInMonths = 6
            }
        };

        var dev2 = dev1.Clone();

        dev2.ProjectDetails.DurationInMonths = 12;

        Console.WriteLine(dev1.ProjectDetails.DurationInMonths); 
        Console.WriteLine(dev2.ProjectDetails.DurationInMonths); 
    }
}