using ConsoleApp17.classes;

namespace ConsoleApp14.Tasks;

public class Task3_3
{
    public static void Run()
    {
        var registry = new PrototypeRegistry();
        
        registry.AddPrototype("BlackGoblinSlave", new WeakGoblin() { Health = 80, Level = 21 });
        registry.AddPrototype("FatOrcBurgerBigTasty", new StrongOrc() { Health = 100, Level = 100 });
        registry.AddPrototype("ElfRunner", new FastElf() { Health = 10, Level = 1 });
        
        
        var orc1 = registry.GetPrototype("FatOrcBurgerBigTasty") as StrongOrc;
        orc1.Level = 1000; 

        var goblin1 = registry.GetPrototype("BlackGoblinSlave") as WeakGoblin;
        goblin1.Health = 82; 
        
        goblin1.PrintInfo();
        orc1.PrintInfo();

    }
}