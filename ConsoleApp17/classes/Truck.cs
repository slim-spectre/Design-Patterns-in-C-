using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class Truck : ITransport
{
    public void Behavior() { Console.WriteLine("I am a Truck and I am driving on the road"); }
}