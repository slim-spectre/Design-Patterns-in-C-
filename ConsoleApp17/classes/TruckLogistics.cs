using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class TruckLogistics : Logistics
{
    public override ITransport CreateTransport() =>  new Truck();
}