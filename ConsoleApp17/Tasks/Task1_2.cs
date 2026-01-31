using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task1_2
{
    public static void Run()
    {
        Sheep dolly = new Sheep("Dolli", 3);

        
        Sheep molli = (Sheep)dolly.Clone();
        
        molli.Name = "Molli";
        
        Console.WriteLine($"Origiinall (NOTTT FAKE!!!!!!): {dolly.Name}, age: {dolly.Age}"); 
        Console.WriteLine($"Clone: {molli.Name}, age: {molli.Age}");   
    }
}