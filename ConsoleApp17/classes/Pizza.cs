namespace ConsoleApp17.classes;

public class Pizza
{
    public int Dough { get; set; }
    public int Sauce { get; set; }

    public bool HasCheese { get; set; }
    public bool HasPepperoni { get; set; }
    public bool HasMushrooms { get; set; }

    public override string ToString()
    {
        return
            $"Dough: {Dough}\n" +
            $"Sauce: {Sauce}\n" +
            $"Cheese: {HasCheese}\n" +
            $"Pepperoni: {HasPepperoni}\n" +
            $"Mushrooms: {HasMushrooms}";
    }
}