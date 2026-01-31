using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class WeakGoblin : IPrototypeRegistryItem
{
    private int _health;
    private int _level;
    public int Health
    {
        get => _health;
        set
        {
            _health = value switch
            {
                < 0 => throw new ArgumentOutOfRangeException(nameof(Health), "Health cannot be less than 0"),
                > 100 => throw new ArgumentOutOfRangeException(nameof(Health), "Health cannot be greater than 100"),
                _ => value
            };
        }
    }

    public int Level
    {
        get =>  _level;

        set
        {
            if(value < 0)
                throw new ArgumentOutOfRangeException(nameof(Level), "Level cannot be less than 0");
            _level = value;
        }
    }
    
    
    
    public IPrototypeRegistryItem Clone()
    {
        return new WeakGoblin()
        {
            Health = _health,
            Level = _level,
        };
    }

    public void PrintInfo()
    {
        Console.WriteLine($"WeakGoblin has {Health} health, {Level} level");
    }
}