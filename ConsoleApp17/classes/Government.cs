namespace ConsoleApp17.classes;

public class Government
{
    private string _name;
    private int _amountOfRulesCreated;

    private static Government _instance;
    
    public string Name
    {
        get => _name;

        set
        {
            if(string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("The name cannot be null or whitespace.");
            _name = value;
        }
    }

    public int AmountOfRulesCreated
    {
        get => _amountOfRulesCreated;

        set
        {
            if(value < 0)
                throw new ArgumentException("The amount of rules cannot be negative.");
            _amountOfRulesCreated = value;
        }
    }

    public static Government GetInstance(string name = "Default", int rules = 0)
    {
        _instance ??= new Government(name,rules);
        return _instance;
    }

    private Government(string name, int amountOfRulesCreated)
    {
        Name = name;
        AmountOfRulesCreated = amountOfRulesCreated;
    }
    
}