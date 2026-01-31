using ConsoleApp17.classes;
using ConsoleApp17.interfaces;

namespace ConsoleApp14.Tasks;

public class Task2_2
{
    public static void Run()
    {
        Logistics logistics = new TruckLogistics();
        ITransport transport = logistics.CreateTransport();
        transport.Behavior();
        
        Logistics logistics2 = new ShipLogistics();
        ITransport transport2 = logistics2.CreateTransport();
        transport2.Behavior();
    }
}