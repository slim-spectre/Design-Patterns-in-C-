using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class ShipLogistics : Logistics
{
    public override ITransport CreateTransport() => new Ship();
}