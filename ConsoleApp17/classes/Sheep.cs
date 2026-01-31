//using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class Sheep : ICloneable
{
    private string _name;
    private int _age;

    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("The name cannot be null or whitespace.");
            _name = value;
        }
    }

    public int Age
    {
        get => _age;
        set
        {
            if (value < 0)
                throw new ArgumentException("The age cannot be negative.");
            _age = value;
        }
    }

    public Sheep(string name, int age)
    {
        Name = name;
        Age = age;
    }

   
    public object Clone()
    {
        return this.MemberwiseClone(); 
    }
}