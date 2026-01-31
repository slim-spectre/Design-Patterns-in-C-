using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class PrototypeRegistry
{
    private Dictionary<string, IPrototypeRegistryItem> _prototypes = new Dictionary<string, IPrototypeRegistryItem>();

    public void AddPrototype(string key,IPrototypeRegistryItem prototype)
    {
        _prototypes[key] =  prototype;
    }

    public IPrototypeRegistryItem? GetPrototype(string key) => _prototypes.ContainsKey(key) 
        ? _prototypes[key].Clone() : null;
}