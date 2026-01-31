using ConsoleApp17.classes;

namespace ConsoleApp17.Tasks;

public class Task1_3
{
    public static void Run()
    {
        
        var pizza = new PizzaBuilder()
            .AddDough(300)
            .AddSauce(150)
            .AddCheese()
            .AddPepperoni()
            .AddMushrooms()
            .Build();

        Console.WriteLine(" Your pizza:");
        Console.WriteLine(pizza);
    }
}