using ConsoleApp17.interfaces;

namespace ConsoleApp17.classes;

public class Ship : ITransport
{
    public void Behavior() { Console.WriteLine("I am a Ship and I am flying under the water...."); }
}