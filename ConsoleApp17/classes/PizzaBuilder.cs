namespace ConsoleApp17.classes;

public class PizzaBuilder
{
    private Pizza _pizza = new Pizza();

    public PizzaBuilder AddDough(int grams)
    {
        _pizza.Dough += grams;
        return this;
    }

    public PizzaBuilder AddSauce(int grams)
    {
        _pizza.Sauce += grams;
        return this;
    }

    public PizzaBuilder AddCheese()
    {
        _pizza.HasCheese = true;
        return this;
    }

    public PizzaBuilder AddPepperoni()
    {
        _pizza.HasPepperoni = true;
        return this;
    }

    public PizzaBuilder AddMushrooms()
    {
        _pizza.HasMushrooms = true;
        return this;
    }

    public Pizza Build()
    {
        return _pizza;
    }
}