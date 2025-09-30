using csharp_11.Interfaces.Vehicle;

namespace csharp_11.Models;

public class Bike : IVehicle
{
    public void TurnLeft()
    {
        Console.WriteLine("Se giró a la izquierda");
    }

    public void TurnRight()
    {
        Console.WriteLine("Se giró a la derecha");
    }

    public void Accelerate()
    {
        Console.WriteLine("Acelerando...");
    }
}